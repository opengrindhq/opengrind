You get an integer array `nums` and an integer `k`.

An element `nums[i]` is **good** when it is strictly bigger than both of these:

- the element `k` places before it, `nums[i - k]`
- the element `k` places after it, `nums[i + k]`

If one of those positions is outside the array, skip it and compare with the other one only.

Return the sum of all the good elements. Return 0 if there are none. Values can repeat, and each good element is added once.

<figure data-figure="question"></figure>

## Constraints

- `2 <= nums.length <= 100`
- `1 <= nums[i] <= 1000`
- `1 <= k <= floor(nums.length / 2)`
