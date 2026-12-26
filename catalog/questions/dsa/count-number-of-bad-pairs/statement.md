You are given a list of integers `nums`. Every two positions `i < j` make a pair, and each pair has two gaps:

- the position gap, `j - i`
- the value gap, `nums[j] - nums[i]`, which can be negative

A pair is **good** when its two gaps are equal, and **bad** when they differ.

Return the number of bad pairs. A list with one value has no pairs, so its answer is 0.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^9`
