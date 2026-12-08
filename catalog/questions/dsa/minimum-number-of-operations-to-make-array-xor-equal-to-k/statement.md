You are given an array `nums` of non-negative integers and a target `k`.

In one operation you choose any element of the array and flip one of its bits: a 0 becomes 1, or a 1 becomes 0. Leading zeros count as bits, so you may switch on a bit above an element's top bit.

Return the fewest operations needed so that, after them, combining every element of the final array with bitwise XOR gives `k`.

## Constraints

- `1 <= nums.length <= 10^5`
- `0 <= nums[i] <= 10^6`
- `0 <= k <= 10^6`
