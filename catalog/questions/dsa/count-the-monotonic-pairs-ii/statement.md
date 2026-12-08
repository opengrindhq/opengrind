You are given an array `nums` of `n` positive integers.

Count the pairs of arrays `(arr1, arr2)` that meet all of these rules:

- Both arrays have length `n` and hold non-negative integers.
- `arr1` never goes down: each entry is at least the entry before it.
- `arr2` never goes up: each entry is at most the entry before it.
- For every position `i`, `arr1[i] + arr2[i] == nums[i]`.

Return the number of such pairs, taken modulo `10^9 + 7`, because the true count may grow huge.

## Constraints

- `1 <= n == nums.length <= 2000`
- `1 <= nums[i] <= 1000`
