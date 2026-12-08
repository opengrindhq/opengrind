A value is dominant in a list when it appears in more than half of the list's places. A list has at most one dominant value.

You are given a list `nums` of length `n`. The whole list is guaranteed to have exactly one dominant value.

A cut after place `i`, for `0 <= i < n - 1`, splits `nums` into a left part, `nums[0]` to `nums[i]`, and a right part, `nums[i + 1]` to `nums[n - 1]`. The cut is valid when both parts have a dominant value and the two dominant values are the same.

Return the smallest `i` that gives a valid cut, or `-1` if no cut is valid.

## Constraints

- `1 <= n <= 10^5`
- `1 <= nums[i] <= 10^9`
- `nums` has exactly one dominant value.
