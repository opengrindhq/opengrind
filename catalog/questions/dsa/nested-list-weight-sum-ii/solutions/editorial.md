## Walk the levels, keeping a running sum

Weights are easiest to get from the top down. Top-level items are at depth 1, their child items at depth 2, and so on. An integer at depth `d` has to count once for every depth from `d` down to the deepest depth `D`, which makes its weight `D - d + 1`.

Walking the levels from the top gives each number that count without knowing `D` in advance. The loop simply stops when no items are left.

Keep two sums. `unweighted` is the sum of all integers seen so far. `total` is the answer so far. At each depth, add that depth's integers to `unweighted`, collect the items of any lists for the next depth, and then add `unweighted` to `total`.

Walk-through on `[5, [-2, [3]]]`:

| Depth | Integers here | unweighted | total |
|---|---|---|---|
| 1 | 5 | 5 | 5 |
| 2 | -2 | 3 | 8 |
| 3 | 3 | 6 | 14 |

The answer is 14. The deepest item is at depth 3, so 5 weighs 3, -2 weighs 2 and 3 weighs 1: 15 - 4 + 3 = 14.

Each item is visited once, so the time is O(n), where n is the number of items. The space is the widest single depth, O(w).
