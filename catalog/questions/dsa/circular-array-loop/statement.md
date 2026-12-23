You are given a circular array `nums` of nonzero integers. Each value says how far to jump from its index. A positive value jumps that many places forward, and a negative value jumps that many places backward.

The array wraps round. The place after the last index is the first index, and the place before the first is the last. A jump longer than the array keeps going round.

<figure data-figure="question"></figure>

A **loop** is a set of indices whose jumps lead round and back to where they began. It counts only if both rules hold:

- Every index in it jumps the same way: all forward or all backward.
- It has more than one index.

Return `true` if the array has a loop that counts, and `false` otherwise.

## Constraints

- `1 <= nums.length <= 5000`
- `-1000 <= nums[i] <= 1000`
- `nums[i] != 0`
