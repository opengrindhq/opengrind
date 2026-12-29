Given an array `nums` of positive integers and an integer `k`, return how many subarrays have a least common multiple of exactly `k`.

- A subarray is one or more neighbouring elements of the array.
- The least common multiple (LCM) of some numbers is the smallest positive integer that every one of them divides evenly. The LCM of a single number is the number itself.
- Subarrays at different positions count separately, even when they hold the same numbers.
- If no subarray has an LCM of `k`, return 0.

The picture shows the first example, with a brace marking each subarray that counts.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 1000`
- `1 <= nums[i], k <= 1000`
