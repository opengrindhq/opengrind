## Recount for every slot

Sort the people tallest first, with ties by the smaller count. Place each person in turn. Try each slot from the front, count the taller-or-equal people standing in front of that slot, and stop at the first slot where the count matches. Every slot is tried, and each count is recomputed from scratch, so this is O(n³) time and O(n) space. At 2000 people it is far too slow.

## Insert tallest first, at the count

Sort the same way: tallest first, ties by the smaller count. When a person is placed, everyone already in the list is at least as tall as them. So the number of people in front of them is just the index where they go. Insert each person at index `k`.

Nobody placed later can change this. A shorter person never counts toward a taller one. A person of the same height placed later has a bigger count, so they always land behind the one placed before them. Two people of the same height can't have the same count in a valid input, so the earlier count never shifts.

The sort costs O(n log n). Each insert shifts the list, at most about n²/2 moves in total, so the time is O(n²) and the space is O(n). At 2000 people that is about two million moves, which is fast.

Walk through the first example, `[[3, 2], [5, 0], [2, 1], [4, 0]]`. Sorted tallest first, it is `[5, 0]`, `[4, 0]`, `[3, 2]`, `[2, 1]`.

| Person | Insert at index | Queue after |
|---|---|---|
| `[5, 0]` | 0 | `[5, 0]` |
| `[4, 0]` | 0 | `[4, 0]`, `[5, 0]` |
| `[3, 2]` | 2 | `[4, 0]`, `[5, 0]`, `[3, 2]` |
| `[2, 1]` | 1 | `[4, 0]`, `[2, 1]`, `[5, 0]`, `[3, 2]` |

The last row is the answer.
