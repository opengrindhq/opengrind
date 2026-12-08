## Reverse one block at a time

Walk the list one block at a time, starting at the head. Keep a `tail` pointer to the last node already placed. Put a dummy node in front of the head so the first block needs no special case.

For a block that should be reversed, take up to `k` nodes and flip their `next` pointers as you go. Then point the previous part at the block's new first node, and point the block's old first node, now its last, at the rest of the list. For a block that should be left alone, move `tail` forward over up to `k` nodes without changing them.

On the first example, `[1, 2, 3, 4, 5]` with `k` set to 2:

| Step | Block | Action | List so far |
|---|---|---|---|
| 1 | 1, 2 | reverse | 2, 1 |
| 2 | 3, 4 | leave alone | 2, 1, 3, 4 |
| 3 | 5 | reverse (one node, no change) | 2, 1, 3, 4, 5 |

The answer is `[2, 1, 3, 4, 5]`.

Each node is visited a fixed number of times, so the time is O(n). Only a few pointers are kept, so the extra space is O(1).

## Reverse every block (wrong)

Reversing every block, with no skipping, looks similar but changes blocks that should be left alone. On `[10, 20, 30, 40, 50, 60]` with `k` set to 2 it gives `[20, 10, 40, 30, 60, 50]` instead of `[20, 10, 30, 40, 60, 50]`.

## Reverse full blocks only (wrong)

Ignoring a short final block that should be reversed leaves its nodes in the wrong order. With `k` set to 3 on `[1, 2, 3, 4, 5, 6, 7, 8]`, the last two nodes should be 8, 7, not 7, 8.
