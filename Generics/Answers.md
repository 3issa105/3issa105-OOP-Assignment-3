# Part 03 — Generics Answers

## Step 2 — What is the same between `StudentStore` and `CourseStore`, and what is different?

- **What is the same:** Both classes wrap a `List<T>` and implement the exact same four operations (`Add`, `GetById`, `GetAll`, `Remove`), looping through the list and comparing `item.Id == id` in `GetById` and `Remove`.
- **What is different:** Only the stored entity type (`Student` vs `Course`) differs. Every line of logic is duplicated solely because each store hard-codes a concrete class name.

## Step 3 — Why does `Store<T>` fail to compile without a constraint?

Compiler error:

```text
error CS1061: 'T' does not contain a definition for 'Id' and no accessible extension method 'Id' accepting a first argument of type 'T' could be found (are you missing a using directive or an assembly reference?)
```

**Why the compiler rejects it:** Without a generic type constraint, `T` could be substituted with any type at runtime (`string`, `int`, `object`, or a custom class with no `Id` property). Because C# checks generic classes at compile time using only the guarantees known about `T` (which by default is just `System.Object`), the compiler has no proof that `T` has an `Id` property and refuses to compile `item.Id`.

## Step 7 — Why does `new Store<string>()` fail to compile?

`Store<T>` is declared with the generic constraint `where T : IHasId`. The `string` class in .NET does not implement `IHasId`, so trying to instantiate `Store<string>` violates the type constraint and produces compile-time error `CS0311` (`The type 'string' cannot be used as type parameter 'T' in the generic type or method 'Store<T>'. There is no implicit reference conversion from 'string' to 'Generics.IHasId'.`).

---

## Final Question — What is the common name for the kind of class built in Steps 4 and 5?

It is commonly called a **Generic Repository** (the **Repository pattern**, specifically a generic in-memory repository keyed by entity ID). It abstracts storage, retrieval by ID, listing, and removal behind a single reusable type parameterized by `T` and constrained to entities that share an identifier contract (`IHasId`).
