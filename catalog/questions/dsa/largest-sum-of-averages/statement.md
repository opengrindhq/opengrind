You are given a list of whole numbers `nums` and a whole number `k`. Cut the list into at most `k` groups. Each group is a non-empty run of neighbouring elements, and every element belongs to exactly one group.

The score of a cut is the sum of its groups' averages. Averages keep their fractions, so the score may not be whole.

Return the largest score any cut can get. An answer within `10^-6` of the true value is accepted.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 100`
- `1 <= nums[i] <= 10^4`
- `1 <= k <= nums.length`
