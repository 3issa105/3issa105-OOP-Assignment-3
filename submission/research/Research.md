# Research Notes — Collections, Span<T> & C# 14 Extension Members

## 1. `IReadOnlyDictionary<TKey, TValue>`
- **Overview:** `IReadOnlyDictionary<TKey, TValue>` represents a generic read-only collection of key/value pairs. It exposes key lookup (`this[TKey]`, `TryGetValue`), `ContainsKey`, `Count`, `Keys`, and `Values` while omitting mutating methods (`Add`, `Remove`, `Clear`) and a setter indexer.
- **Comparison with `Dictionary<TKey, TValue>`:** `Dictionary<TKey, TValue>` implements `IReadOnlyDictionary<TKey, TValue>` alongside `IDictionary<TKey, TValue>`. Returning `IReadOnlyDictionary<TKey, TValue>` (ideally backed by `ReadOnlyDictionary<TKey, TValue>`) prevents callers from accidentally or intentionally modifying internal dictionary state.
- **References:**
  - Microsoft Learn — `IReadOnlyDictionary<TKey,TValue>` Interface (`System.Collections.Generic`)
  - .NET Runtime / API Design Guidelines on returning read-only collection interfaces

## 2. `SortedDictionary<TKey, TValue>`
- **Overview:** A key/value dictionary implemented internally using a self-balancing Red-Black binary search tree.
- **Ordering vs. `Dictionary<TKey, TValue>`:** `Dictionary<TKey, TValue>` stores keys in hash buckets in an unspecified order, whereas `SortedDictionary<TKey, TValue>` always keeps keys sorted according to `IComparer<TKey>`.
- **Lookup Speed:** `O(log n)` for search, insertion, and deletion versus `O(1)` average time for `Dictionary<TKey, TValue>`.
- **When to use:** When entries are added/removed dynamically and callers always need sorted iteration by key without re-sorting on every read.
- **References:**
  - Microsoft Learn — `SortedDictionary<TKey,TValue>` Class (`System.Collections.Generic`)
  - C# Collection Performance Comparisons (`Dictionary` vs `SortedDictionary` vs `SortedList`)

## 3. `Span<T>` and `ReadOnlySpan<T>`
- **Overview:** `Span<T>` is a `ref struct` holding a managed reference (`ref T`) and a length (`int`), providing a type-safe, zero-allocation window over contiguous memory.
- **Zero-copy slicing:** Calling `.AsSpan().Slice(...)` on arrays, `stackalloc` buffers, or strings (`ReadOnlySpan<char>`) creates a lightweight view without allocating new arrays or substrings on the managed heap.
- **Key Limitation:** Because `Span<T>` is a `ref struct`, it must stay on the stack — it cannot be boxed, assigned to `object` or interfaces, stored as a field on a class, or used across `await` or `yield` boundaries (use `Memory<T>` / `ReadOnlyMemory<T>` when heap storage or async flow is required).
- **References:**
  - Microsoft Learn — Memory- and span-related types (`Span<T>`, `ReadOnlySpan<T>`, `Memory<T>`)
  - Microsoft Learn — `Span<T>` Struct (`System`)

## 4. Extension Members in C# 14 (.NET 10)
- **Overview:** C# 14 introduces `extension` blocks inside non-generic static classes, allowing types to be extended not just with instance extension methods, but also with extension properties, static extension methods/properties, and user-defined operators.
- **Before vs. After:** Classic extension methods attach `this` to the first parameter of each static method (`public static int WordCount(this string s)`). C# 14 groups members under `extension(string source)` for instance properties/methods (`text.WordCount`) and `extension(string)` for static extensions (`string.EmptyValue`).
- **References:**
  - Microsoft Learn — Extension members (C# Programming Guide / What's new in C# 14)
  - .NET 10 / C# 14 Language Feature Specification for Extension Members
