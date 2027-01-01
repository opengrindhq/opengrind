You get a list of positive integers `nums` and two integers, `modulo` and `k`. A position `i` is marked when `nums[i] % modulo` equals `k`.

A part is one or more numbers that sit next to each other in the list. Let `cnt` be the number of marked positions in a part. The part is interesting when `cnt % modulo` equals `k`.

Return how many parts are interesting. Parts at different positions count separately, even when they hold the same numbers.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^9`
- `1 <= modulo <= 10^9`
- `0 <= k < modulo`
