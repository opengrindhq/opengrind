You are given a list of non-negative integers, `nums`, of length `n`. Go through it from left to right in `n - 1` steps, numbered from 0. Step `i` looks at two neighbours, `nums[i]` and `nums[i + 1]`:

- If the two values are equal, double `nums[i]` and set `nums[i + 1]` to 0.
- If they differ, change nothing.

Each step sees the values that the steps before it left behind.

After the last step, move every zero to the end of the list. The other values keep their order. Return the resulting list, which still has `n` values.

<figure data-figure="question"></figure>

## Constraints

- `2 <= nums.length <= 2000`
- `0 <= nums[i] <= 1000`
