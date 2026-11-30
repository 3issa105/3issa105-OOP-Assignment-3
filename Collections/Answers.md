# Part 02 — Collections & Extension Methods

## Task 2.1 — Research: IReadOnlyDictionary & SortedDictionary

### What is `IReadOnlyDictionary<TKey, TValue>`?
`IReadOnlyDictionary<TKey, TValue>` is an interface in `System.Collections.Generic` that exposes read-only access to a collection of key/value pairs. It lets callers look up values by key (`this[TKey]`, `TryGetValue`), check if a key exists (`ContainsKey`), read `Count`, and iterate over `Keys`, `Values`, and `KeyValuePair<TKey, TValue>` entries without exposing `Add`, `Remove`, `Clear`, or a setter indexer.

### What is `SortedDictionary<TKey, TValue>`?
`SortedDictionary<TKey, TValue>` is a generic dictionary implementation backed by a self-balancing binary search tree (a Red-Black tree). Every entry is automatically kept sorted by its key (using the default `Comparer<TKey>.Default` or a custom `IComparer<TKey>`), so iterating over the dictionary always yields items in ascending key order.

### How `IReadOnlyDictionary` differs from `Dictionary` (and why public methods return it)
`Dictionary<TKey, TValue>` is a concrete mutable class: callers can add, overwrite, or delete entries freely. `IReadOnlyDictionary<TKey, TValue>` is a read-only contract (which `Dictionary<TKey, TValue>` itself implements). When a public method returns `IReadOnlyDictionary<TKey, TValue>`, it communicates intent at compile time and prevents callers from mutating internal state through the returned reference (especially when wrapped in `ReadOnlyDictionary<TKey, TValue>`, which also blocks casting back to `Dictionary<TKey, TValue>`).

### How `SortedDictionary` differs from `Dictionary` (ordering, lookup speed, and when to choose it)
- **Ordering:** `Dictionary<TKey, TValue>` stores keys in hash buckets and makes no ordering guarantee (order depends on insertion/removal history), whereas `SortedDictionary<TKey, TValue>` always maintains keys in sorted order.
- **Lookup speed:** `Dictionary<TKey, TValue>` uses hashing for `O(1)` average lookup, insertion, and removal. `SortedDictionary<TKey, TValue>` uses a binary search tree, so lookup, insertion, and removal all take `O(log n)` time.
- **When to choose `SortedDictionary`:** Choose it when you frequently insert or remove items and always need the entries sorted by key when iterating (such as event schedules, leaderboards keyed by score/timestamp, or range-ordered reports) without sorting the entire collection on every read.

---

## Task 2.2 — Pick the Collection

- **S1:** `Dictionary` — It maps each national ID key to a student object in `O(1)` average lookup time, which easily handles thousands of lookups per day.
- **S2:** `HashSet` — It enforces uniqueness automatically and rejects duplicate course tags in `O(1)` average time.
- **S3:** `List` — It preserves insertion order by index and allows duplicate grade values to appear multiple times.
- **S4:** `IReadOnlyDictionary` — It allows callers to look up course prices by key while hiding mutating operations like `Add`, `Remove`, and item assignment.
- **S5:** `SortedDictionary` — It keeps sessions sorted by their start-time key at all times even as new sessions are inserted at arbitrary moments.
- **S6:** `IEnumerable` — It supports single-pass lazy iteration (e.g. with `yield return`), allowing the caller to stop early without computing or allocating the rest of the sequence.
