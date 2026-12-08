Call two values `x` and `y` a close pair when their difference, the larger minus the smaller, is at most the smaller of the two. A value may be paired with itself, and a pair does not need two different positions in the list.

Given an array `nums`, look at every close pair that can be made from it, and compute the bitwise XOR of each pair.

Return the largest XOR among all close pairs. If the only close pairs are a value with itself, the answer is 0.

## Constraints

- `1 <= nums.length <= 50`
- `1 <= nums[i] <= 100`
