You are given an array of integers, `nums`, and a positive integer `k`. A part is a run of one or more neighbouring values.

For every part of at most `k` values, add its largest value to its smallest value. Return the total of all those sums.

<figure data-figure="question"></figure>

In a part of one value, that value is both the largest and the smallest, so it is added twice. Two parts that hold the same values in different places both count.

The total can be too big for a 32-bit integer.

## Constraints

- `1 <= nums.length <= 80000`
- `1 <= k <= nums.length`
- `-10^6 <= nums[i] <= 10^6`
