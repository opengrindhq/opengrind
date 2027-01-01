You are given a list `nums` that holds only `0` and `1`.

A subarray is a run of neighbouring values taken in order. A subarray is alternating when no two neighbouring values in it are the same. A single value counts as alternating, because it has no neighbours to clash with.

Count the alternating subarrays of `nums` and return the count. Two subarrays are different when they start or end at different positions, even if their values match.

The picture shows the first example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 10^5`
- `nums[i]` is `0` or `1`
