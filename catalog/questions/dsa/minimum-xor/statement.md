You are given a list of integers, `nums`.

The XOR of two numbers compares them in binary, one place at a time. The result has a 1 in each place where they differ, and a 0 where they are the same. Most languages write it `a ^ b`.

<figure data-figure="question"></figure>

Take every pair of numbers at two different positions in `nums`. Return the smallest XOR that any pair gives. Return only that value, not the pair.

The same number may appear at two positions. That pair counts, and its XOR is 0.

## Constraints

- `2 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^9`
