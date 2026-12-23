You get a list of integers `nums`. Rearrange its values so that they zigzag: `nums[0] < nums[1] > nums[2] < nums[3]`, and so on to the end.

Every `<` and `>` is strict, so two equal values can't be side by side. Values may repeat, and the input always has at least one arrangement that works. If there are several, any of them is accepted. A list with one value is already done.

<figure data-figure="question"></figure>

Change `nums` in place and return nothing.

## Constraints

- `1 <= nums.length <= 5 * 10^4`
- `0 <= nums[i] <= 5000`
- `nums` has at least one valid arrangement.
