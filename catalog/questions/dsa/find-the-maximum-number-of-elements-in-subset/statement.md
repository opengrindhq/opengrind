You get a list `nums` of positive integers. Choose a subset of its elements. Two copies of the same value are two separate elements.

A subset is good when its values can be arranged into this shape, for some positive integer `x` and some `k` of at least 0: `x`, then each value squared, up to a middle value `x^(2^k)`, then the same values back down in reverse. For `k` equal to 0 the shape is just `x` on its own. Every element of the subset must be used in the shape, and the shape must use nothing else.

Return the largest number of elements in a good subset.

## Constraints

- `2 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^9`
