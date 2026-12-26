A value is dominant in a list when it fills more than half of the list's places. A list has at most one dominant value.

You are given a list `nums` of `n` integers, with places counted from 0. The whole list always has a dominant value.

A cut after place `i` splits `nums` in two. The left part is `nums[0]` to `nums[i]`, and the right part is `nums[i + 1]` to `nums[n - 1]`. Neither part may be empty, so `0 <= i < n - 1`.

<figure data-figure="question"></figure>

A cut is valid when both parts have a dominant value and the two dominant values are the same.

Return the smallest `i` that gives a valid cut. Return `-1` if no cut is valid, which includes a list of one place.

## Constraints

- `1 <= n <= 10^5`
- `1 <= nums[i] <= 10^9`
- `nums` has exactly one dominant value.
