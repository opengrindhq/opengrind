You are given a list of non-negative integers `nums`. One move picks an index `i` and any non-negative integer `x`, then replaces `nums[i]` with `nums[i] & (nums[i] ^ x)`. Here `&` is bitwise AND and `^` is bitwise XOR. The effect is that you can turn any set bits of `nums[i]` into 0, and you can never turn a 0 bit into 1.

You may make moves as often as you like, on any indexes. Return the largest value that the XOR of the elements can reach.

## Constraints

- `1 <= nums.length <= 10^5`
- `0 <= nums[i] <= 10^8`
