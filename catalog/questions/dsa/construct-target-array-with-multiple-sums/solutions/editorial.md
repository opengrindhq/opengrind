## Undo one subtraction at a time

Read the process backwards. The entry that was set last now holds the sum of everything, so call it `largest`. Let `rest` be the sum of the other entries. Before that last move, this entry held `largest - rest`, which must be at least 1.

Keep taking the largest entry, undo its move, and put the result back. Stop when an entry is 1 (every entry is 1, so the array is the start), or when the entries can't come from a move. This is correct, but one entry can need many undos in a row. For `[1000000000, 1, 1]` the largest entry drops by only 2 each round, which is about 5 × 10^8 rounds.

Time: one heap step per undo, so up to about 10^9 undos in the worst case. Space: O(n).

## Take the remainder (the fast way)

The same entry can be undone many times in a row, and each undo takes away `rest` again. So one step does the whole job: replace `largest` by `largest mod rest`. If that remainder is 0, no valid earlier value exists, unless `rest` is 1. If `rest` is 1, the array is `[x, 1]` and is always possible.

On the first example, `[3, 5, 9]`, with `rest` = sum of the others:

| Largest | Rest | Remainder | Array after |
|---|---|---|---|
| 9 | 8 | 1 | [3, 5, 1] |
| 5 | 4 | 1 | [3, 1, 1] |
| 3 | 2 | 1 | [1, 1, 1], all ones: true |

Each round is one heap pop and one push, so the time is O(r log n) for r rounds, and the space is O(n).
