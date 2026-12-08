## Try every stored point as the corner across from the query

A square is fixed once you know the corner across from the query. So for a query `(x, y)`, look at each stored point `(px, py)`. It can be that corner only if it is off the query's row and column by the same amount, that is `|px - x| = |py - y|` and `px != x`. Then the other two corners are `(px, y)` and `(x, py)`. The square is complete if both are stored.

The straightforward version keeps every point in a list. For each candidate it scans the whole list to count the other two corners. That is O(n²) per count, which is too slow at the limits.

## Keep a count for each distinct point

Store a count for each distinct point, so a repeated point adds one to its count instead of a second entry. Then, for a query, go through the distinct points once. For each candidate, the number of squares it makes is:

the count of the candidate × the count of `(px, y)` × the count of `(x, py)`

Each copy of the candidate is a separate point, so the product multiplies them in. A missing corner has count 0, so it contributes nothing.

On the first example, after adding `(2, 2)`, `(2, 6)` and `(6, 2)`, the query `(6, 6)` finds one candidate: `(2, 2)`, which is on the diagonal with side 4. Its other corners `(2, 6)` and `(6, 2)` each have count 1, so the answer is 1 × 1 × 1 = 1. The query `(4, 4)` has three candidates, `(2, 2)`, `(2, 6)` and `(6, 2)`, but for each one a needed corner is not stored (for `(2, 2)` they are `(2, 4)` and `(4, 2)`), so its count is 0 and the answer is 0.

Each add is O(1). Each count is O(d), where d is the number of distinct points stored. With at most 3000 calls in total, this fits the limits.
