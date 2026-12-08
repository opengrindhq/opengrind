## Check every position

Walk the list from left to right. At each position, compare the stored value with the position. The first match is the answer; if the walk ends with no match, the answer is `-1`.

This is always correct and needs no extra memory: O(n) time, O(1) space. At the size limit of fewer than 10,000 values, it is fast enough.

On the first example, `arr = [-5, 1, 3, 4, 9]`: position 0 holds -5, not 0. Position 1 holds 1, a match. The walk stops after two checks and returns 1.

## Search for the first value that is not below its position

The values are distinct and sorted, so value minus position never gets smaller as you move right. Each step to the right adds at least 0 to that gap. So the positions where the value is at least the position form a block that runs to the end of the list.

Search for the first position in that block with a halving search. Then check whether that position is an exact match. If any match exists, it must sit in this block, and the first position of the block is the smallest one.

The first example, `arr = [-5, 1, 3, 4, 9]`, with the range from 0 to 5: the middle position 2 holds 3, which is at least 2, so the range becomes 0 to 2. The middle position 1 holds 1, at least 1, so the range becomes 0 to 1. The middle position 0 holds -5, below 0, so the range becomes 1 to 1. Position 1 holds 1, a match.

This is O(log n) time and O(1) space.
