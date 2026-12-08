## Scan every occurrence

Collect the positions where `c` occurs. For each index, measure the distance to every one of those positions and keep the smallest. This is correct because the nearest copy is simply the minimum over all of them.

The cost is the number of indices times the number of copies, O(n·k) time. When `c` is rare this is fine. When it is common, as in a string that is half `b`s, it does thousands of checks for each of 10,000 positions. That is a lot of repeated work, though it still fits the limits.

## Two passes

The nearest copy of `c` to an index is either on its left or on its right. Find each side separately.

The left pass walks from the start and remembers the last copy it passed. The distance to that copy is the best left distance. The right pass walks from the end and remembers the last copy it passed, giving the best right distance. Keep the smaller of the two at each index.

Each pass touches every index once, so this is O(n) time and O(n) space for the answer. A copy is never needed twice.

On `tomatoes` with `c = o`, the copies are at indices 1 and 5.

| Index | 0 | 1 | 2 | 3 | 4 | 5 | 6 | 7 |
|---|---|---|---|---|---|---|---|---|
| Left pass | none | 0 | 1 | 2 | 3 | 0 | 1 | 2 |
| Right pass | 1 | 0 | 3 | 2 | 1 | 0 | none | none |
| Answer | 1 | 0 | 1 | 2 | 1 | 0 | 1 | 2 |

Index 2 is one step from the copy on its left, so the left pass wins. Index 4 is one step from the copy on its right, so the right pass wins. Each index keeps the smaller of the two.
