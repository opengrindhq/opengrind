## Try every start

From each start position, add values one at a time to a set until it holds k different values. That gives the shortest part beginning there. Keep the shortest part found, and keep the earlier start on a tie. This is correct, but for each of n starts it may scan up to n positions: O(n^2) time, O(n) space for the set.

## Grow and shrink with counts

Keep a count of each value inside the current part, plus a left and a right edge. Add the value at the right edge. If the part now holds more than k different values, remove the value at the left edge and move that edge inward until only k remain. When it holds exactly k, shrink further while the value at the left edge appears more than once, since dropping one copy keeps k different values. The part is now the shortest one ending at the right edge. Record it only if it is strictly shorter than the best so far, so the earliest start wins a tie.

Each position is added once and removed at most once, so the total work is O(n) time. The counts hold at most n distinct values, so the space is O(n).

Walkthrough on values 4, 1, 1, 2, 3 with k = 3:

- Right edge at positions 0 to 2: the part 4, 1, 1 holds only 2 different values.
- Right edge at position 3 (value 2): the part 4, 1, 1, 2 holds exactly 3. The value 4 appears once, so nothing shrinks. Best so far is positions 0 to 3.
- Right edge at position 4 (value 3): the part now holds 4 values, so drop the 4 from the left. What remains, 1, 1, 2, 3, has 3 distinct values, but 1 appears twice, so drop one 1. The part is positions 2 to 4. Its length is 3, shorter than 4, so it becomes the best.

The answer is [2, 4].
