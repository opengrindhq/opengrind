You get a list of integers, `nums`, indexed from 0.

Pick three positions `a < b < c`. They don't have to be next to each other. They form a peak triple when `nums[b]` is larger than both `nums[a]` and `nums[c]`.

<figure data-figure="question"></figure>

Return the smallest sum `nums[a] + nums[b] + nums[c]` of any peak triple. If there is no peak triple, return `-1`.

## Constraints

- `3 <= nums.length <= 50`
- `1 <= nums[i] <= 50`
