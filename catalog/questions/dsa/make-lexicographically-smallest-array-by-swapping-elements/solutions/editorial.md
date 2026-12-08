## Join every pair that can swap

Swaps can be chained. If 3 can trade with 5, and 5 can trade with 8, then the value 3 can reach the position of 8 even though 3 and 8 are too far apart to swap directly. So think of each position as a node, and join two positions whenever their values differ by at most the limit. Each connected group can then arrange its own values in any order across its positions.

Use union-find to build the groups, checking every pair of positions. The answer for a group is its values in sorted order, placed in the group's positions in sorted order. This is correct, but checking all pairs costs O(n²) with the union-find work on top. At 10⁵ values there are about 5 billion pairs, which is far too slow.

## Sort the values and cut them into blocks

Sort the positions by their values. Two values end up in the same group exactly when every neighbour between them, in sorted order, is within the limit. So walking the sorted values, cut a new block wherever a value is more than the limit above the one before it. Each block is one group.

Inside a block, the positions in increasing order take the block's values in increasing order. That gives the smallest list the group can produce, because the earliest position gets the smallest value it can reach.

Time is O(n log n) for the sort and O(n) for the scan. Space is O(n).

Walkthrough on the first example, `nums = [5, 3, 9, 1, 8]` with `limit = 2`.

- Sorted values: 1 (position 3), 3 (position 1), 5 (position 0), 8 (position 4), 9 (position 2).
- Gaps between neighbours: 2, 2, 3, 1. The gap of 3 is over the limit, so the blocks are {1, 3, 5} and {8, 9}.
- Block {1, 3, 5} sits at positions 0, 1, 3, so those positions take 1, 3, 5.
- Block {8, 9} sits at positions 2, 4, so those positions take 8, 9.

The answer is `[1, 3, 8, 5, 9]`.
