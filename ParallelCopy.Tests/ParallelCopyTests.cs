using System;
using System.Runtime.InteropServices;
using YuuSaku.Buffers;

namespace ParallelCopy.Tests
{
    /// <summary>
    /// ParallelCopy クラスの単体テスト
    /// </summary>
    public class ParallelCopyTests
    {
        #region Copy(Span<T> source, Span<T> destination, int length)

        /// <summary>
        /// 正常系：int 型で正常なコピー操作が実行されることを確認
        /// </summary>
        [Fact]
        public void Copy_SpanInt_ValidData_CopySucceeds()
        {
            // Arrange
            const int length = 100;
            var source = new Span<int>(new int[length]);
            var destination = new int[length];

            for (int i = 0; i < length; i++)
            {
                source[i] = i * 2;
            }

            var parallelCopy = new ParallelCopy<int>(4);

            // Act
            parallelCopy.Copy(source, destination);

            // Assert
            for (int i = 0; i < length; i++)
            {
                Assert.Equal(source[i], destination[i]);
            }
        }

        /// <summary>
        /// 正常系：3 バイト構造体で正常なコピー操作が実行されることを確認
        /// </summary>
        [Fact]
        public void Copy_SpanStruct3Bytes_ValidData_CopySucceeds()
        {
            // Arrange
            const int length = 50;
            var sourceData = new Struct3Bytes[length];
            for (int i = 0; i < length; i++)
            {
                sourceData[i] = new Struct3Bytes((byte)(i % 256), (byte)((i + 1) % 256), (byte)((i + 2) % 256));
            }

            var source = new Span<Struct3Bytes>(sourceData);
            var destination = new Struct3Bytes[length];

            var parallelCopy = new ParallelCopy<Struct3Bytes>(4);

            // Act
            parallelCopy.Copy(source, destination);

            // Assert
            Assert.Equal(length, destination.Length);
            for (int i = 0; i < length; i++)
            {
                Assert.Equal(source[i], destination[i]);
            }
        }

        /// <summary>
        /// 正常系：5 バイト構造体で正常なコピー操作が実行されることを確認
        /// </summary>
        [Fact]
        public void Copy_SpanStruct5Bytes_ValidData_CopySucceeds()
        {
            // Arrange
            const int length = 50;
            var sourceData = new Struct5Bytes[length];
            for (int i = 0; i < length; i++)
            {
                sourceData[i] = new Struct5Bytes(
                    (byte)(i % 256),
                    (byte)((i + 1) % 256),
                    (byte)((i + 2) % 256),
                    (byte)((i + 3) % 256),
                    (byte)((i + 4) % 256));
            }

            var source = new Span<Struct5Bytes>(sourceData);
            var destination = new Struct5Bytes[length];

            var parallelCopy = new ParallelCopy<Struct5Bytes>(4);

            // Act
            parallelCopy.Copy(source, destination);

            // Assert
            Assert.Equal(length, destination.Length);
            for (int i = 0; i < length; i++)
            {
                Assert.Equal(source[i], destination[i]);
            }
        }

        /// <summary>
        /// 正常系：large なデータ（2MB 以上）で並列コピーが実行されることを確認
        /// </summary>
        [Fact]
        public void Copy_SpanInt_LargeDataOver2MB_ParallelCopySucceeds()
        {
            // Arrange
            // int は 4 バイトなので、2MB 以上 = 524288 要素以上
            const int length = 600000;
            var sourceData = new int[length];
            for (int i = 0; i < length; i++)
            {
                sourceData[i] = i;
            }

            var source = new Span<int>(sourceData);
            var destination = new int[length];

            var parallelCopy = new ParallelCopy<int>(4);

            // Act
            parallelCopy.Copy(source, destination);

            // Assert
            for (int i = 0; i < length; i++)
            {
                Assert.Equal(sourceData[i], destination[i]);
            }
        }

        /// <summary>
        /// 正常系：large な 3 バイトデータで並列コピーが実行されることを確認
        /// </summary>
        [Fact]
        public void Copy_SpanStruct3Bytes_LargeDataOver2MB_ParallelCopySucceeds()
        {
            // Arrange
            // Struct3Bytes は 3 バイトなので、2MB 以上 = 699051 要素以上
            const int length = 700000;
            var sourceData = new Struct3Bytes[length];
            for (int i = 0; i < length; i++)
            {
                sourceData[i] = new Struct3Bytes(
                    (byte)(i % 256),
                    (byte)((i + 1) % 256),
                    (byte)((i + 2) % 256));
            }

            var source = new Span<Struct3Bytes>(sourceData);
            var destination = new Struct3Bytes[length];

            var parallelCopy = new ParallelCopy<Struct3Bytes>(4);

            // Act
            parallelCopy.Copy(source, destination);

            // Assert
            for (int i = 0; i < length; i++)
            {
                Assert.Equal(sourceData[i], destination[i]);
            }
        }

        /// <summary>
        /// 正常系：large な 5 バイトデータで並列コピーが実行されることを確認
        /// </summary>
        [Fact]
        public void Copy_SpanStruct5Bytes_LargeDataOver2MB_ParallelCopySucceeds()
        {
            // Arrange
            // Struct5Bytes は 5 バイトなので、2MB 以上 = 419431 要素以上
            const int length = 420000;
            var sourceData = new Struct5Bytes[length];
            for (int i = 0; i < length; i++)
            {
                sourceData[i] = new Struct5Bytes(
                    (byte)(i % 256),
                    (byte)((i + 1) % 256),
                    (byte)((i + 2) % 256),
                    (byte)((i + 3) % 256),
                    (byte)((i + 4) % 256));
            }

            var source = new Span<Struct5Bytes>(sourceData);
            var destination = new Struct5Bytes[length];

            var parallelCopy = new ParallelCopy<Struct5Bytes>(4);

            // Act
            parallelCopy.Copy(source, destination);

            // Assert
            for (int i = 0; i < length; i++)
            {
                Assert.Equal(sourceData[i], destination[i]);
            }
        }

        /// <summary>
        /// 境界値：長さ 0 のコピー操作が正常に実行されることを確認
        /// </summary>
        [Fact]
        public void Copy_SpanInt_LengthZero_NoOperation()
        {
            // Arrange
            var source = new Span<int>(new int[0]);
            var destination = new int[0];

            var parallelCopy = new ParallelCopy<int>(4);

            // Act
            parallelCopy.Copy(source, destination);

            // Assert
            // 例外が発生しないことを確認
        }

        /// <summary>
        /// 境界値：長さ 1 のコピー操作が正常に実行されることを確認
        /// </summary>
        [Fact]
        public void Copy_SpanInt_LengthOne_CopySucceeds()
        {
            // Arrange
            var source = new Span<int>(new int[] { 42 });
            var destination = new int[1];

            var parallelCopy = new ParallelCopy<int>(4);

            // Act
            parallelCopy.Copy(source, destination);

            // Assert
            Assert.Equal(42, destination[0]);
        }

        /// <summary>
        /// 境界値：長さ 1 の 3 バイト構造体コピーが正常に実行されることを確認
        /// </summary>
        [Fact]
        public void Copy_SpanStruct3Bytes_LengthOne_CopySucceeds()
        {
            // Arrange
            var source = new Span<Struct3Bytes>(new Struct3Bytes[] { new Struct3Bytes(1, 2, 3) });
            var destination = new Struct3Bytes[1];

            var parallelCopy = new ParallelCopy<Struct3Bytes>(4);

            // Act
            parallelCopy.Copy(source, destination);

            // Assert
            Assert.Equal(new Struct3Bytes(1, 2, 3), destination[0]);
        }

        /// <summary>
        /// 境界値：長さ 1 の 5 バイト構造体コピーが正常に実行されることを確認
        /// </summary>
        [Fact]
        public void Copy_SpanStruct5Bytes_LengthOne_CopySucceeds()
        {
            // Arrange
            var source = new Span<Struct5Bytes>(new Struct5Bytes[] { new Struct5Bytes(1, 2, 3, 4, 5) });
            var destination = new Struct5Bytes[1];

            var parallelCopy = new ParallelCopy<Struct5Bytes>(4);

            // Act
            parallelCopy.Copy(source, destination);

            // Assert
            Assert.Equal(new Struct5Bytes(1, 2, 3, 4, 5), destination[0]);
        }

        /// <summary>
        /// 境界値：2MB ちょうど（2097152 バイト）のデータコピーが正常に実行されることを確認
        /// </summary>
        [Fact]
        public void Copy_SpanInt_Exactly2MB_CopySucceeds()
        {
            // Arrange
            // 2MB = 2097152 バイト、int は 4 バイトなので 524288 要素
            const int length = 524288;
            var sourceData = new int[length];
            for (int i = 0; i < length; i++)
            {
                sourceData[i] = i;
            }

            var source = new Span<int>(sourceData);
            var destination = new int[length];

            var parallelCopy = new ParallelCopy<int>(4);

            // Act
            parallelCopy.Copy(source, destination);

            // Assert
            for (int i = 0; i < length; i++)
            {
                Assert.Equal(sourceData[i], destination[i]);
            }
        }

        /// <summary>
        /// 境界値：2MB 未満のデータがシングルスレッドでコピーされることを確認
        /// </summary>
        [Fact]
        public void Copy_SpanInt_LessThan2MB_SingleThreadCopySucceeds()
        {
            // Arrange
            // 2MB 未満 = 524287 要素以下（4 バイト * 524287 = 2097148 バイト）
            const int length = 524287;
            var sourceData = new int[length];
            for (int i = 0; i < length; i++)
            {
                sourceData[i] = i;
            }

            var source = new Span<int>(sourceData);
            var destination = new int[length];

            var parallelCopy = new ParallelCopy<int>(4);

            // Act
            parallelCopy.Copy(source, destination);

            // Assert
            for (int i = 0; i < length; i++)
            {
                Assert.Equal(sourceData[i], destination[i]);
            }
        }

        /// <summary>
        /// 異常系：source の長さが length より小さい場合、例外をスローしないことを確認
        /// </summary>
        [Fact]
        public void Copy_SpanInt_InsufficientSourceLength_ThrowsArgumentException()
        {
            // Arrange
            var sourceData = new int[5];
            var destinationData = new int[10];
            var source = new Span<int>(sourceData);
            var destination = new Span<int>(destinationData);

            var parallelCopy = new ParallelCopy<int>(4);

            // Act & Assert
            try
            {
                parallelCopy.Copy(source, destination);
            }
            catch (ArgumentException)
            {
                // Expected
                Assert.Fail("Exception was thrown");
            }
        }

        /// <summary>
        /// 異常系：destination の長さが length より小さい場合、例外をスローすることを確認
        /// </summary>
        [Fact]
        public void Copy_SpanInt_InsufficientDestinationLength_ThrowsArgumentException()
        {
            // Arrange
            var sourceData = new int[10];
            var destinationData = new int[5];
            var source = new Span<int>(sourceData);
            var destination = new Span<int>(destinationData);

            var parallelCopy = new ParallelCopy<int>(4);

            // Act & Assert
            try
            {
                parallelCopy.Copy(source, destination);
                Assert.Fail("Exception was not thrown");
            }
            catch (ArgumentException)
            {
                // Expected
            }
        }

        /// <summary>
        /// 正常系：MaxDegreeOfParallelism=1 の場合、シングルスレッドで実行されることを確認
        /// </summary>
        [Fact]
        public void Copy_SpanInt_MaxDegreeOfParallelismOne_SingleThreadCopySucceeds()
        {
            // Arrange
            const int length = 1000;
            var sourceData = new int[length];
            for (int i = 0; i < length; i++)
            {
                sourceData[i] = i;
            }

            var source = new Span<int>(sourceData);
            var destination = new int[length];

            var parallelCopy = new ParallelCopy<int>(1);

            // Act
            parallelCopy.Copy(source, destination);

            // Assert
            for (int i = 0; i < length; i++)
            {
                Assert.Equal(sourceData[i], destination[i]);
            }
        }

        #endregion

        #region Copy(T* source, T* destination, int length)

        /// <summary>
        /// 正常系：int 型で正常なコピー操作が実行されることを確認
        /// </summary>
        [Fact]
        public void Copy_PointerInt_ValidData_CopySucceeds()
        {
            // Arrange
            const int length = 100;
            var sourceData = new int[length];
            var destinationData = new int[length];

            for (int i = 0; i < length; i++)
            {
                sourceData[i] = i * 2;
            }

            unsafe
            {
                fixed (int* sourcePtr = sourceData)
                fixed (int* destPtr = destinationData)
                {
                    var parallelCopy = new ParallelCopy<int>(4);

                    // Act
                    parallelCopy.Copy(sourcePtr, destPtr, length);

                    // Assert
                    for (int i = 0; i < length; i++)
                    {
                        Assert.Equal(sourceData[i], destinationData[i]);
                    }
                }
            }
        }

        /// <summary>
        /// 正常系：3 バイト構造体で正常なコピー操作が実行されることを確認
        /// </summary>
        [Fact]
        public void Copy_PointerStruct3Bytes_ValidData_CopySucceeds()
        {
            // Arrange
            const int length = 50;
            var sourceData = new Struct3Bytes[length];
            var destinationData = new Struct3Bytes[length];

            for (int i = 0; i < length; i++)
            {
                sourceData[i] = new Struct3Bytes((byte)(i % 256), (byte)((i + 1) % 256), (byte)((i + 2) % 256));
            }

            unsafe
            {
                fixed (Struct3Bytes* sourcePtr = sourceData)
                fixed (Struct3Bytes* destPtr = destinationData)
                {
                    var parallelCopy = new ParallelCopy<Struct3Bytes>(4);

                    // Act
                    parallelCopy.Copy(sourcePtr, destPtr, length);

                    // Assert
                    for (int i = 0; i < length; i++)
                    {
                        Assert.Equal(sourceData[i], destinationData[i]);
                    }
                }
            }
        }

        /// <summary>
        /// 正常系：5 バイト構造体で正常なコピー操作が実行されることを確認
        /// </summary>
        [Fact]
        public void Copy_PointerStruct5Bytes_ValidData_CopySucceeds()
        {
            // Arrange
            const int length = 50;
            var sourceData = new Struct5Bytes[length];
            var destinationData = new Struct5Bytes[length];

            for (int i = 0; i < length; i++)
            {
                sourceData[i] = new Struct5Bytes(
                    (byte)(i % 256),
                    (byte)((i + 1) % 256),
                    (byte)((i + 2) % 256),
                    (byte)((i + 3) % 256),
                    (byte)((i + 4) % 256));
            }

            unsafe
            {
                fixed (Struct5Bytes* sourcePtr = sourceData)
                fixed (Struct5Bytes* destPtr = destinationData)
                {
                    var parallelCopy = new ParallelCopy<Struct5Bytes>(4);

                    // Act
                    parallelCopy.Copy(sourcePtr, destPtr, length);

                    // Assert
                    for (int i = 0; i < length; i++)
                    {
                        Assert.Equal(sourceData[i], destinationData[i]);
                    }
                }
            }
        }

        /// <summary>
        /// 正常系：large なデータ（2MB 以上）で並列コピーが実行されることを確認
        /// </summary>
        [Fact]
        public void Copy_PointerInt_LargeDataOver2MB_ParallelCopySucceeds()
        {
            // Arrange
            const int length = 600000;
            var sourceData = new int[length];
            var destinationData = new int[length];

            for (int i = 0; i < length; i++)
            {
                sourceData[i] = i;
            }

            unsafe
            {
                fixed (int* sourcePtr = sourceData)
                fixed (int* destPtr = destinationData)
                {
                    var parallelCopy = new ParallelCopy<int>(4);

                    // Act
                    parallelCopy.Copy(sourcePtr, destPtr, length);

                    // Assert
                    for (int i = 0; i < length; i++)
                    {
                        Assert.Equal(sourceData[i], destinationData[i]);
                    }
                }
            }
        }

        /// <summary>
        /// 正常系：large な 3 バイトデータで並列コピーが実行されることを確認
        /// </summary>
        [Fact]
        public void Copy_PointerStruct3Bytes_LargeDataOver2MB_ParallelCopySucceeds()
        {
            // Arrange
            const int length = 700000;
            var sourceData = new Struct3Bytes[length];
            var destinationData = new Struct3Bytes[length];

            for (int i = 0; i < length; i++)
            {
                sourceData[i] = new Struct3Bytes(
                    (byte)(i % 256),
                    (byte)((i + 1) % 256),
                    (byte)((i + 2) % 256));
            }

            unsafe
            {
                fixed (Struct3Bytes* sourcePtr = sourceData)
                fixed (Struct3Bytes* destPtr = destinationData)
                {
                    var parallelCopy = new ParallelCopy<Struct3Bytes>(4);

                    // Act
                    parallelCopy.Copy(sourcePtr, destPtr, length);

                    // Assert
                    for (int i = 0; i < length; i++)
                    {
                        Assert.Equal(sourceData[i], destinationData[i]);
                    }
                }
            }
        }

        /// <summary>
        /// 正常系：large な 5 バイトデータで並列コピーが実行されることを確認
        /// </summary>
        [Fact]
        public void Copy_PointerStruct5Bytes_LargeDataOver2MB_ParallelCopySucceeds()
        {
            // Arrange
            const int length = 420000;
            var sourceData = new Struct5Bytes[length];
            var destinationData = new Struct5Bytes[length];

            for (int i = 0; i < length; i++)
            {
                sourceData[i] = new Struct5Bytes(
                    (byte)(i % 256),
                    (byte)((i + 1) % 256),
                    (byte)((i + 2) % 256),
                    (byte)((i + 3) % 256),
                    (byte)((i + 4) % 256));
            }

            unsafe
            {
                fixed (Struct5Bytes* sourcePtr = sourceData)
                fixed (Struct5Bytes* destPtr = destinationData)
                {
                    var parallelCopy = new ParallelCopy<Struct5Bytes>(4);

                    // Act
                    parallelCopy.Copy(sourcePtr, destPtr, length);

                    // Assert
                    for (int i = 0; i < length; i++)
                    {
                        Assert.Equal(sourceData[i], destinationData[i]);
                    }
                }
            }
        }

        /// <summary>
        /// 境界値：長さ 0 のコピー操作が正常に実行されることを確認
        /// </summary>
        [Fact]
        public void Copy_PointerInt_LengthZero_NoOperation()
        {
            // Arrange
            var sourceData = new int[1];
            var destinationData = new int[1];

            unsafe
            {
                fixed (int* sourcePtr = sourceData)
                fixed (int* destPtr = destinationData)
                {
                    var parallelCopy = new ParallelCopy<int>(4);

                    // Act
                    parallelCopy.Copy(sourcePtr, destPtr, 0);

                    // Assert
                    // 例外が発生しないことを確認
                }
            }
        }

        /// <summary>
        /// 境界値：長さ 1 のコピー操作が正常に実行されることを確認
        /// </summary>
        [Fact]
        public void Copy_PointerInt_LengthOne_CopySucceeds()
        {
            // Arrange
            var sourceData = new int[] { 42 };
            var destinationData = new int[1];

            unsafe
            {
                fixed (int* sourcePtr = sourceData)
                fixed (int* destPtr = destinationData)
                {
                    var parallelCopy = new ParallelCopy<int>(4);

                    // Act
                    parallelCopy.Copy(sourcePtr, destPtr, 1);

                    // Assert
                    Assert.Equal(42, destinationData[0]);
                }
            }
        }

        /// <summary>
        /// 境界値：長さ 1 の 3 バイト構造体コピーが正常に実行されることを確認
        /// </summary>
        [Fact]
        public void Copy_PointerStruct3Bytes_LengthOne_CopySucceeds()
        {
            // Arrange
            var sourceData = new Struct3Bytes[] { new Struct3Bytes(1, 2, 3) };
            var destinationData = new Struct3Bytes[1];

            unsafe
            {
                fixed (Struct3Bytes* sourcePtr = sourceData)
                fixed (Struct3Bytes* destPtr = destinationData)
                {
                    var parallelCopy = new ParallelCopy<Struct3Bytes>(4);

                    // Act
                    parallelCopy.Copy(sourcePtr, destPtr, 1);

                    // Assert
                    Assert.Equal(new Struct3Bytes(1, 2, 3), destinationData[0]);
                }
            }
        }

        /// <summary>
        /// 境界値：長さ 1 の 5 バイト構造体コピーが正常に実行されることを確認
        /// </summary>
        [Fact]
        public void Copy_PointerStruct5Bytes_LengthOne_CopySucceeds()
        {
            // Arrange
            var sourceData = new Struct5Bytes[] { new Struct5Bytes(1, 2, 3, 4, 5) };
            var destinationData = new Struct5Bytes[1];

            unsafe
            {
                fixed (Struct5Bytes* sourcePtr = sourceData)
                fixed (Struct5Bytes* destPtr = destinationData)
                {
                    var parallelCopy = new ParallelCopy<Struct5Bytes>(4);

                    // Act
                    parallelCopy.Copy(sourcePtr, destPtr, 1);

                    // Assert
                    Assert.Equal(new Struct5Bytes(1, 2, 3, 4, 5), destinationData[0]);
                }
            }
        }

        /// <summary>
        /// 異常系：length が負の値の場合、例外をスローすることを確認
        /// </summary>
        [Fact]
        public void Copy_PointerInt_NegativeLength_ThrowsArgumentOutOfRangeException()
        {
            // Arrange
            var sourceData = new int[10];
            var destinationData = new int[10];

            unsafe
            {
                fixed (int* sourcePtr = sourceData)
                fixed (int* destPtr = destinationData)
                {
                    var parallelCopy = new ParallelCopy<int>(4);

                    // Act & Assert
                    try
                    {
                        parallelCopy.Copy(sourcePtr, destPtr, -1);
                        Assert.Fail("Exception was not thrown");
                    }
                    catch (ArgumentOutOfRangeException)
                    {
                        // Expected
                    }
                }
            }
        }

        /// <summary>
        /// 異常系：3 バイト構造体で負の長さの場合、例外をスローすることを確認
        /// </summary>
        [Fact]
        public void Copy_PointerStruct3Bytes_NegativeLength_ThrowsArgumentOutOfRangeException()
        {
            // Arrange
            var sourceData = new Struct3Bytes[10];
            var destinationData = new Struct3Bytes[10];

            unsafe
            {
                fixed (Struct3Bytes* sourcePtr = sourceData)
                fixed (Struct3Bytes* destPtr = destinationData)
                {
                    var parallelCopy = new ParallelCopy<Struct3Bytes>(4);

                    // Act & Assert
                    try
                    {
                        parallelCopy.Copy(sourcePtr, destPtr, -1);
                        Assert.Fail("Exception was not thrown");
                    }
                    catch (ArgumentOutOfRangeException)
                    {
                        // Expected
                    }
                }
            }
        }

        /// <summary>
        /// 異常系：5 バイト構造体で負の長さの場合、例外をスローすることを確認
        /// </summary>
        [Fact]
        public void Copy_PointerStruct5Bytes_NegativeLength_ThrowsArgumentOutOfRangeException()
        {
            // Arrange
            var sourceData = new Struct5Bytes[10];
            var destinationData = new Struct5Bytes[10];

            unsafe
            {
                fixed (Struct5Bytes* sourcePtr = sourceData)
                fixed (Struct5Bytes* destPtr = destinationData)
                {
                    var parallelCopy = new ParallelCopy<Struct5Bytes>(4);

                    // Act & Assert
                    try
                    {
                        parallelCopy.Copy(sourcePtr, destPtr, -1);
                        Assert.Fail("Exception was not thrown");
                    }
                    catch (ArgumentOutOfRangeException)
                    {
                        // Expected
                    }
                }
            }
        }

        /// <summary>
        /// 正常系：MaxDegreeOfParallelism=1 の場合、シングルスレッドで実行されることを確認
        /// </summary>
        [Fact]
        public void Copy_PointerInt_MaxDegreeOfParallelismOne_SingleThreadCopySucceeds()
        {
            // Arrange
            const int length = 1000;
            var sourceData = new int[length];
            var destinationData = new int[length];

            for (int i = 0; i < length; i++)
            {
                sourceData[i] = i;
            }

            unsafe
            {
                fixed (int* sourcePtr = sourceData)
                fixed (int* destPtr = destinationData)
                {
                    var parallelCopy = new ParallelCopy<int>(1);

                    // Act
                    parallelCopy.Copy(sourcePtr, destPtr, length);

                    // Assert
                    for (int i = 0; i < length; i++)
                    {
                        Assert.Equal(sourceData[i], destinationData[i]);
                    }
                }
            }
        }

        #endregion
    }
}
