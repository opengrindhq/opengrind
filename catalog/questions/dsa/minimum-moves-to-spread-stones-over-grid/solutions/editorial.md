## Pair spare stones with empty cells, remembering the best total for each set of filled cells

Moving one stone is easy. What's hard is deciding which stone fills which empty cell.

### From moves to pairs

A cell with stones keeps one of them. The rest are spare. A cell with 3 stones has 2 spare ones. There are 9 stones for 9 cells, so there are exactly as many spare stones as empty cells.

A stone's cost is the rows it crosses plus the columns it crosses. This is the Manhattan distance. Nothing blocks a stone, since cells can hold several.

Why does a cell keep one? Suppose its last stone left. Another stone would have to come in. The first could stay instead, and the other walk on in its place, for no more moves.

So the task is to pair each spare stone with an empty cell, for the least total distance.

### The nearest stone is a trap

The obvious plan is to go through the empty cells and give each one the nearest spare stone left. The picture below runs it on the fourth example. Watch what A's choice leaves for B.

<figure data-figure="nearest-first"></figure>

A saves 1 move by taking P. B and C then pay 3 more between them. So a choice can't be judged on its own. We have to compare full totals.

The safe way is to try every pairing. The first spare stone goes to any empty cell, the next to any cell still empty, and so on. If one cell holds all 9 stones, 8 are spare. That gives 8 × 7 × … × 1 = 40,320 pairings, and they repeat a lot of work.

### Where pairings meet

Take two ways to start. P goes to A and Q to B, for 1 + 4 = 5 moves. Or P goes to B and Q to A, for 1 + 2 = 3 moves.

Both have filled A and B, and both have only R left, with only C to fill. So the start at 5 can never beat the start at 3. **For each set of filled cells, only the least total matters.**

We place the spare stones in a fixed order. Each one fills one cell, so the number of filled cells says which stone is next.

To store a set, give each empty cell one bit, which is 1 once the cell is filled. The bits together make one integer, called a bitmask. A is the lowest bit, so A and C filled is binary `101`, which is 5.

In the picture below, each set has a column. Watch the column for A and B, where the totals 5 and 3 meet.

<figure data-figure="filled-sets"></figure>

The answer is the least total in the last column, where every empty cell is filled. This is dynamic programming over subsets, or bitmask DP.

### Why nothing is missed

From every set, we try every empty cell for the next stone. So every pairing is a path from the first column to the last. We drop a total only when the same set has one at least as low, and that one can finish in all the same ways.

Filling a cell turns a bit on, so the mask grows. Going through masks from 0 up, every total for a set arrives before we go on from it.

A set must start at infinity, meaning "not reached yet". If it starts at 0, no real total can look lower. On the fourth example that mistake returns 0, but the answer is 4.

### Cost

With `e` empty cells there are `2^e` sets, and each tries at most `e` cells. That is O(2^e · e) time and O(2^e) space. Here `e` is at most 8, so there are at most 256 sets and 1,024 moves to try.
