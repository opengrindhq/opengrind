You are given an array `nums` of `n` positive integers, indexed from `0`.

A cut after index `i`, for `0 <= i <= n - 2`, splits the array into two parts. The left part is indices `0` to `i`, and the right part is indices `i + 1` to `n - 1`. The cut is good when the product of the left part and the product of the right part are coprime. That means their greatest common divisor is `1`.

The picture below shows every cut of `nums = [6, 5, 10, 7]`.

<figure data-figure="question"></figure>

Return the smallest index `i` such that the cut after index `i` is good. Return `-1` if no cut is good. An array with one value has no cut, so its answer is `-1`.

## Constraints

- `1 <= n == nums.length <= 10^4`
- `1 <= nums[i] <= 10^6`
