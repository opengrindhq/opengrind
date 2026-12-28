## Work out the power of every subsequence

There are two choices here, one inside the other. First pick a subsequence. Then pick numbers inside it that add up to `k`. We call that inner choice a group.

The simplest way follows the question. Go through every subsequence, find every group inside it, and count the groups that add up to `k`. That count is the power.

The picture below does this for the fourth example, one subsequence at a time. Watch the two green rows as they fill.

<figure data-figure="every-column"></figure>

This is correct, but far too slow. Each number is in the group, in the subsequence only, or in neither. That makes 3ⁿ pairs to look at, and adding up each group takes up to `n` steps. The time is O(3ⁿ · n). The groups found in one subsequence can take O(2ⁿ) space.

## Weighted count of groups by sum

The picture finds the same group again and again, once in every subsequence that holds it. So turn the count around. Pick the group first, then ask how many subsequences hold it.

The group's own numbers must be there. Every other number is free: it can be in the subsequence or not. So each number outside the group doubles the count.

Now go through the numbers one at a time. Each one has three options:

- **In the group.** Then it is in the subsequence too. The group's sum grows by `x`.
- **In the subsequence only.** The group's sum stays the same.
- **In neither.** The sum stays the same again.

Only the sum of the group matters for what comes next. So keep one box for each sum from 0 to `k`. Box `s` counts the ways to pick a group with sum `s`, and a subsequence that holds it. A new number `x` changes it like this:

`ways[s] = 2 × ways[s] + ways[s - x]`

The picture below fills one row for each number. Before each step, find the blue box and the orange box, and work out the new one yourself.

<figure data-figure="sums-table"></figure>

Counting choices by the sum they reach is called a knapsack. It is a kind of dynamic programming, where each answer is built from smaller ones.

### One row is enough

Each row only reads the row above it, so the code keeps one row and writes over it. Now the order matters. The picture below goes from low sums to high. Watch the box for sum 2 when only the first 1 has been added.

<figure data-figure="low-first"></figure>

A single 1 seemed to add up to 2, because its box had already been changed. So go from high sums to low. Then `ways[s - x]` still holds the count from before `x`.

### Why it's correct

Every pair of a subsequence and a group inside it gives each number exactly one of the three options. No pair is missed or counted twice. The answer is the number of pairs whose group adds up to `k`, which is `ways[k]`.

A number bigger than `k` can't join the group, but it still doubles every box. On `nums = [2, 5]` with `k = 2`, skipping the 5 returns 1. The answer is 2, for `[2]` and `[2, 5]`.

### Cost

Each of the `n` numbers updates `k + 1` boxes, with constant work on each. That is O(n · k) time, about 10,000 updates at most. The row takes O(k) space.

The counts can pass what 64 bits hold, so take the remainder at every update. The code only adds and multiplies, so this doesn't change the result.
