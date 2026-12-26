You are given a list of integers `nums` in strictly increasing order, and a positive integer `diff`.

An arithmetic triplet is three positions `i < j < k` whose values climb by exactly `diff` each time:

- `nums[j] - nums[i] == diff`
- `nums[k] - nums[j] == diff`

The three positions don't have to be neighbours, and triplets may share positions.

Return the number of arithmetic triplets. If there are none, return 0.

<figure data-figure="question"></figure>

## Constraints

- `3 <= nums.length <= 200`
- `0 <= nums[i] <= 200`
- `1 <= diff <= 50`
- `nums` is strictly increasing, so no value repeats.
