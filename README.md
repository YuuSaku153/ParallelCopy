# ParallelCopy

A high-performance parallel memory copy library for .NET that utilizes multiple threads to accelerate large memory copy operations.

並列処理を活用して大規模なメモリコピー操作を高速化する .NET 用高性能ライブラリです。

## Features / 特徴

- **Parallel Copy Operations**: Automatically uses multiple threads for large memory copies<br/>
  大規模なメモリコピーを自動的に複数スレッドで実行
- **Configurable Parallelism**: Adjustable degree of parallelism (default: CPU cores / 2, max 8)<br/>
  並列度を設定可能（デフォルト：CPU コア数 / 2、最大 8）
- **Type-Safe**: Generic implementation with unmanaged type constraints<br/>
  unmanaged 型制約による型安全性の実装
- **Span-Based API**: Modern Span<T> and pointer-based interfaces<br/>
  最新の Span<T> およびポインタベースのインターフェース

## Usage / 使用方法

### Basic Usage / 基本的な使い方

```csharp
using YuuSaku.Buffers;

// Create instance with default parallelism (CPU cores / 2, max 8)
var copier = new ParallelCopy<byte>();

// Copy using Span<T>
Span<byte> source = new byte[1024 * 1024 * 10];
Span<byte> destination = new byte[1024 * 1024 * 10];
copier.Copy(source, destination);

// Or copy using pointers
fixed (byte* src = source)
fixed (byte* dst = destination)
{
	copier.Copy(src, dst, source.Length);
}
```

### Custom Parallelism / カスタムの並列度

```csharp
// Set maximum degree of parallelism (1-8)
var copier = new ParallelCopy<int>(maxDegreeOfParallelism: 4);
```

## Important Notes / 重要な注意事項

1. **Overlapping Memory Regions**: This class **cannot** be used when source and destination memory regions overlap.<br/>
   **メモリ領域の重複**: ソースとデスティネーションのメモリ領域が重なっている場合は使用できません。

2. **Parallel Execution Threshold**: Parallel processing is only activated for copies of **2MB or larger**. Smaller copies use single-threaded execution.<br/>
   **並列実行の閾値**: 並列処理は**2MB 以上**のコピーでのみ有効になります。2MB 未満のコピーはシングルスレッドで実行されます。

3. **Maximum Parallelism**: The maximum degree of parallelism is capped at **8**, regardless of CPU core count.<br/>
   **最大並列度**: CPU コア数に関わらず、並列度の最大値は**8**に制限されます。

## API / API

### Constructor / コンストラクタ

- `ParallelCopy()` - Creates instance with default parallelism (CPU cores / 2, max 8)<br/>
  デフォルトの並列度（CPU コア数 / 2、最大 8）でインスタンスを作成
- `ParallelCopy(int maxDegreeOfParallelism)` - Creates instance with custom parallelism (1-8)<br/>
  カスタムの並列度（1-8）でインスタンスを作成

### Methods / メソッド

- `void Copy(Span<T> source, Span<T> destination)` - Copies data using Span<T><br/>
  Span<T> を使用してデータをコピー
  - Throws `ArgumentException` if destination is shorter than source<br/>
	デスティネーションがソースより短い場合、`ArgumentException` をスロー

- `void Copy(T* source, T* destination, int length)` - Copies data using pointers<br/>
  ポインタを使用してデータをコピー
  - Throws `ArgumentOutOfRangeException` if length is negative<br/>
	長さが負の場合、`ArgumentOutOfRangeException` をスロー

## Requirements / 要件

- .NET 10.0 or later<br/>
  .NET 10.0 以降

## License / ライセンス

MIT License
