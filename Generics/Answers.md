# Part 03 — Generics Answers

## Step 2 — What is the same between `StudentStore` and `CourseStore`, and what is different?

- **What is the same:** Both classes wrap a `List<T>` and implement the exact same four operations (`Add`, `GetById`, `GetAll`, `Remove`), looping through the list and comparing `item.Id == id` in `GetById` and `Remove`.
- **What is different:** Only the stored entity type (`Student` vs `Course`) differs. Every line of logic is duplicated solely because each store hard-codes a concrete class name.
