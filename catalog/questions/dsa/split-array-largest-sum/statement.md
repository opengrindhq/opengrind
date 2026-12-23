You are given an array of whole numbers `nums` and an integer `k`. Cut `nums` into exactly `k` parts. Each part is one or more numbers that sit next to each other, and every number is in exactly one part.

<figure data-figure="question"></figure>

The score of a cut is its largest part sum. Return the smallest score any cut can reach.

## Constraints

- `1 <= nums.length <= 1000`
- `0 <= nums[i] <= 10^6`
- `1 <= k <= min(50, nums.length)`
