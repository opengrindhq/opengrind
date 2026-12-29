You are given an array `nums` of positive integers and a positive integer `k`.

A subarray, or run, is one or more elements that sit next to each other in the array. Its greatest common divisor (GCD) is the largest integer that divides every element of the run with no remainder. The GCD of a single element is that element.

<figure data-figure="question"></figure>

Return how many runs have a GCD of exactly `k`. Runs that start or end at different positions count separately, even when their values are the same. If no run has GCD `k`, return 0.

## Constraints

- `1 <= nums.length <= 1000`
- `1 <= nums[i], k <= 10^9`
