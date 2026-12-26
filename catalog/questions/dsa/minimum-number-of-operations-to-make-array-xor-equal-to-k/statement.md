You are given an array `nums` of integers, none of them negative, and a target `k`.

In one operation you choose any element of the array and flip one of its bits: a 0 becomes 1, or a 1 becomes 0. Leading zeros count as bits, so you may switch on a bit above an element's top bit.

Return the fewest operations that make the bitwise XOR of the whole array equal to `k`. If it already equals `k`, return 0.

You may flip bits of the same element more than once. Values in `nums` can repeat.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 10^5`
- `0 <= nums[i] <= 10^6`
- `0 <= k <= 10^6`
