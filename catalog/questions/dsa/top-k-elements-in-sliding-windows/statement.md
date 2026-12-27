You are given a list of integers `nums`, a window size `size`, and a count `top`. The window covers `size` values in a row. It starts at the left end and slides one place right at a time, until it reaches the right end.

<figure data-figure="question"></figure>

For each window, list its `top` largest values, from largest to smallest. Return these lists in window order, starting with the leftmost window.

- Values may be negative, and may repeat. Equal values count separately, so a window with two 5s and `top = 2` can list both.
- The window always fits, so there are `nums.length - size + 1` lists.

## Constraints

- `1 <= size <= nums.length <= 10^5`
- `1 <= top <= size`
- `top <= 50`
- `-10^4 <= nums[i] <= 10^4`
