## Try every set of houses

Every set of houses is either allowed or not. A set is allowed when no two neighbours are both in it, and the first and last houses count as neighbours. Check every set, and keep the largest total among the allowed ones.

This is correct, and it is easy to check by hand. But there are 2 to the power of n sets, so a row of 100 houses has more sets than any computer can list. It passes the small tests and fails the large ones.

## Two straight-row runs

In a ring, the only pair that can break the rule is the first house and the last house. So any allowed set skips the first house, or skips the last house, or skips both. Solve the straight-row problem for each case and keep the better answer. The case that skips both is never better than one of the other two, so it needs no run of its own.

A straight-row problem is solved with two running totals. `take` is the best total so far when the current house is taken, and `skip` is the best when it is not. Taking the current house adds its money to `skip`, and skipping it keeps the better of the two totals.

On `[4, 5, 1, 3]`, skip the first house and solve `[5, 1, 3]`: the totals go 5, then 5 and 1, then 8, so the best is 8. Skip the last house and solve `[4, 5, 1]`: the best is 5. The answer is the larger, 8.

The run reads each house once, so the time is O(n) and the space is O(1). A single house has an empty run on one side, so it is handled on its own.
