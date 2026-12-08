## Build every ordering, then remove repeats

Keep a running total and a list of picks. At each step, try every candidate that still fits, add it, and recurse with the amount left. When the amount left is zero, store the picks. Sort each stored list and keep it in a set, so the same combination reached in another order is stored once. This is correct, but the search tries every order: its time grows exponentially with the target.

## Backtrack from a start index

Sort the candidates first. From a partial list, try only candidates from the current index onwards. Recursing with the same index lets a candidate be picked again. Recursing with a later index means no combination is ever built in two orders. Stop a branch when the amount left is zero, which is a combination to keep, or when the next candidate is bigger than the amount left, because the list is sorted and no later candidate fits either.

Take `candidates = [4, 5, 9]` with target 13. After sorting, the search goes:

| Picks so far | Left | Next choices | Result |
|---|---|---|---|
| 4 | 9 | 4, 5, 9 | |
| 4, 4 | 5 | 4, 5 | |
| 4, 4, 4 | 1 | none fit | dead end |
| 4, 4, 5 | 0 | | keep [4, 4, 5] |
| 4, 5 | 4 | none fit | dead end |
| 4, 9 | 0 | | keep [4, 9] |
| 5 | 8 | 5 | |
| 5, 5 | 3 | none fit | dead end |
| 9 | 4 | none fit | dead end |

The answer is `[[4, 4, 5], [4, 9]]`. Each finished combination is found once, and each dead end is cut as soon as no candidate fits. With `c` candidates, target `t` and smallest candidate `m`, the search tree has about `c^(t/m)` nodes in the worst case. The recursion is `t/m` deep, so the extra space is O(t/m), not counting the output.
