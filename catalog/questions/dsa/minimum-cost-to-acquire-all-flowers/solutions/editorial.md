## Buy at the first uncovered type

Sort the types so the smallest flower comes first. Walk the list from the start. The first flower not yet covered must be paid for. Buy it, count one purchase, and skip every flower whose type is up to four above it, since those are free now. Then continue from the next flower that is not covered.

Why this is safe: an uncovered flower of type `t` can only be freed by a purchase at a type from `t - 4` to `t`. Buying `t` itself reaches at least as far up as any of those, and every flower below `t` is already covered. So swapping in a purchase at `t` never costs more.

Walk-through on the first example, `flowers = [3, 9, 1, 2, 3, 10, 14]`. Sorted, it is `1, 2, 3, 3, 9, 10, 14`.

| Step | First uncovered | Buy | Frees up to | Purchases so far |
|---|---|---|---|---|
| 1 | 1 | yes | 5 | 1 |
| 2 | 9 | yes | 13 | 2 |
| 3 | 14 | yes | 18 | 3 |

Step 1 frees the 1, 2 and both 3s. Step 2 frees 9 and 10. Step 3 frees 14. The answer is 3.

Complexity: sorting takes O(n log n) time. The walk after that is one pass, O(n). The sorted copy takes O(n) space.
