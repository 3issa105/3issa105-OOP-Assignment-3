# Part 03 — answers

---

## BlockedUsers

- Time complexity before: `O(N * M)` (where `N` is `blockedIds.Count` = 50,000 and `M` is `requestIds.Length` = 5,000), because `List<int>.Contains` performs a linear scan on every request.
- Time (ms) before: `17 ms` (`found=5000`)
- What did you change? Changed `BuildBlockedIds` to return a `HashSet<int>` and updated `CountBlocked` to look up IDs in a `HashSet<int>` (creating one if an arbitrary `IEnumerable<int>` is passed).
- Time complexity after: `O(M)` when given a `HashSet<int>` (`O(1)` average per `Contains` check), or `O(N + M)` if building the `HashSet<int>` from another sequence.
- Time (ms) after: `0 ms` (`found=5000`)

---

## Students

- What was the problem?
  `StudentCatalog.GetAllStudents()` built and returned a `List<Student>` containing all 1,000,000 `Student` objects eagerly in memory before returning, even though `Program.cs` breaks out of the loop after printing just 3 students.

- What did you change?
  Changed `GetAllStudents()` to return `IEnumerable<Student>` and `yield return` each `Student` one at a time. When the caller stops after 3 iterations, execution stops immediately and the remaining 999,997 `Student` objects are never created.
