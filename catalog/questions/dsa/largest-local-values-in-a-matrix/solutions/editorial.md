## Sort the nine numbers of each block

There is no trick to find here. The care goes into two things: which blocks exist, and where each answer goes.

A block needs three rows and three columns. So its top left corner can't be in the last two rows or the last two columns. That leaves `n - 2` rows and `n - 2` columns of corners, which is exactly the shape of the answer. The block with its corner at `(r, c)` fills `res[r][c]`.

The plainest way to get the largest of nine numbers is to sort them and take the last. The picture below does that for each block of the third example. Watch the row of nine under the grids: eight of them are grey each time.

<figure data-figure="sort-block"></figure>

This is correct. Nine numbers take a fixed amount of time to sort, so with about `n²` blocks the time is O(n²). Beyond the answer it keeps nine numbers, which is O(1) space.

But a full order is more than we asked for. We build a list and sort it for every block, then use one number.

## Keep the largest number of each block

The largest number needs no order. Read the nine numbers once and remember the largest so far, `mx`. A number that isn't larger than `mx` can't change the answer, so it can be dropped at once.

The picture below runs the third example, one row of a block at a step. Watch `mx`. In the first two blocks, the top row already holds the 9 and nothing beats it. In the lower blocks it starts at 6 and is replaced once.

<figure data-figure="every-block"></figure>

`mx` starts again at 0 for each block. If it carried over, the 9 would stay the answer for the lower blocks, which don't hold it. Starting at 0 is safe because every number is at least 1. If the grid could hold negative numbers, start from the block's first number instead.

### Why nothing is missed

The two offsets `dr` and `dc` each take the values 0, 1 and 2. Together they name all nine places of the block, and no place outside it. Corners run from 0 to `n - 3`, so `r + dr` never goes past the last row.

Leaving out part of the block is the usual slip. Reading only the middle and the four numbers beside it misses the 99 in the corner of `corner-max-trap`. Reading two rows and two columns misses the 50 in `third-row-max-trap`.

### Cost

There are `(n - 2)²` blocks, and each takes nine looks. For `n = 100` that is 9,604 blocks and 86,436 looks. Nine never grows with `n`, so the time is O(n²). Beyond the answer, only `mx` and a few positions are kept, so the extra space is O(1).
