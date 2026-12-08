You are given a list of whole numbers `nums` and a whole number `k`. Cut the list into at most `k` groups. Each group is a non-empty run of neighbouring elements, and every element belongs to exactly one group.

The score of a cut is the sum, over all groups, of each group's average. The groups' averages need not be whole numbers, so the score need not be whole either.

Return the largest score you can get from any cut. An answer within `10^-6` of the true value is accepted.

## Constraints

- `1 <= nums.length <= 100`
- `1 <= nums[i] <= 10^4`
- `1 <= k <= nums.length`
