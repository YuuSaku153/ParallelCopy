using System.Runtime.CompilerServices;

namespace YuuSaku.Buffers
{
    /// <summary>
    /// Performs parallel memory copy operations using multiple threads.<br/>
    /// 複数のスレッドを使用して並列メモリコピー操作を実行します。
    /// </summary>
    /// <typeparam name="T">
    /// The unmanaged type of elements to copy.<br/>
    /// コピーする要素の unmanaged 型。</typeparam>
    /// <remarks>
    /// Note: This class cannot be used when source and destination memory regions overlap.<br/>
    /// 注意事項：ソースとデスティネーションのメモリ領域が重なっている場合は使用不可です。
    /// </remarks>
    public unsafe class ParallelCopy<T> where T : unmanaged
    {
        private readonly Action<int> _cachedAction;
        private readonly ParallelOptions _parallelOptions;

        private nint _source;
        private nint _destination;
        private long _chunkSize;
        private long _copyLength;

        /// <summary>
        /// Initializes a new instance of the <see cref="ParallelCopy{T}"/> class.<br/>
        /// <see cref="ParallelCopy{T}"/> クラスの新しいインスタンスを初期化します。
        /// </summary>
        ///  <param name="maxDegreeOfParallelism">
        ///  Set the maximum degree of parallelism for copy operations.<br/>
        /// コピー操作の並列処理の最大数を設定します。</param>
        public ParallelCopy(int maxDegreeOfParallelism)
        {
            Execute(0);
            _cachedAction = Execute;
            var parallelNumber = Math.Max(1, Math.Min(maxDegreeOfParallelism, 8));
            _parallelOptions = new ParallelOptions { MaxDegreeOfParallelism = parallelNumber };
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ParallelCopy{T}"/> class.<br/>
        /// <see cref="ParallelCopy{T}"/> クラスの新しいインスタンスを初期化します。
        /// </summary>
        public ParallelCopy()
        {
            Execute(0);
            _cachedAction = Execute;
            var parallelNumber = Math.Max(2, Math.Min((Environment.ProcessorCount / 2), 8));
            _parallelOptions = new ParallelOptions { MaxDegreeOfParallelism = parallelNumber };
        }

        /// <summary>
        /// Copies data from source span to destination span in parallel.<br/>
        /// ソーススパンからデスティネーションスパンへデータを並列にコピーします。<br/>
        /// </summary>
        /// <param name="source">The source span to copy from.<br/>
        /// コピー元のスパン。</param>
        /// <param name="destination">The destination span to copy to.<br/>
        /// コピー先のスパン。</param>
        /// <exception cref="ArgumentException">Thrown when the destination span is shorter than the source span.<br/>
        /// デスティネーションスパンがソーススパンより短い場合にスローされます。</exception>
        public void Copy(Span<T> source, Span<T> destination)
        {
            if (source.Length > destination.Length)
            {
                throw new ArgumentException("Destination is too short.", nameof(destination));
            }

            fixed (T* src = source)
            fixed (T* dst = destination)
            {
                Copy(src, dst, source.Length);
            }
        }

        /// <summary>
        /// Copies data from source pointer to destination pointer in parallel.<br/>
        /// ソースポインタからデスティネーションポインタへデータを並列にコピーします。<br/>
        /// </summary>
        /// <param name="source">The source pointer to copy from.<br/>
        /// コピー元のポインタ。</param>
        /// <param name="destination">The destination pointer to copy to.<br/>
        /// コピー先のポインタ。</param>
        /// <param name="length">The number of elements to copy.<br/>
        /// コピーする要素の数。</param>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when the length is negative.<br/>
        /// 長さが負の値の場合にスローされます。</exception>
        public void Copy(T* source, T* destination, int length)
        {
            if (length < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(length), "Length cannot be negative");
            }

            var parallelOptions = _parallelOptions;
            long copyLength = sizeof(T) * (long)length;

            // 2MB未満ならシングルスレッド
            if (copyLength < (1024 * 1024 * 2) || parallelOptions.MaxDegreeOfParallelism <= 1)
            {
                Unsafe.CopyBlock((void*)destination, (void*)source, (uint)copyLength);
                return;
            }

            // 分割数
            int chunkCount = parallelOptions.MaxDegreeOfParallelism * 8;

            // 1スレッドあたりの処理サイズを計算
            long chunkSize = (copyLength + (long)chunkCount - 1) / (long)chunkCount;

            // ループに必要な情報をセット
            _source = (nint)source;
            _destination = (nint)destination;
            _chunkSize = chunkSize;
            _copyLength = copyLength;

            Parallel.For(0, chunkCount, parallelOptions, Execute);
        }

        /// <summary>
        /// Executes the copy operation for a specific chunk.<br/>
        /// 特定のチャンクに対してコピー操作を実行します。
        /// </summary>
        /// <param name="i">The chunk index to process.<br/>
        /// 処理するチャンクのインデックス。</param>
        private void Execute(int i)
        {
            long start = (long)i * _chunkSize;
            if (start >= _copyLength) return;

            long length = Math.Min(_chunkSize, _copyLength - start);
            uint blockSize = (uint)((_chunkSize + sizeof(T) - 1) / sizeof(T));

            for (int j = 0; j < sizeof(T); j++)
            {
                uint blockLength = (uint)Math.Min(length, blockSize);
                length -= blockSize;
                Unsafe.CopyBlock((void*)(_destination + start + blockSize * j), (void*)(_source + start + blockSize * j), blockLength);
            }
        }
    }
}
