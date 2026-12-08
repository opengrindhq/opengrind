You get `nums` and an integer `k`. For each start index `i` with `i + k <= nums.length`, the window starting at `i` is the `k` consecutive values from `nums[i]` to `nums[i + k - 1]`. Its XOR is those values XORed together.

In one change, you replace any single value with any non-negative integer.

Return the fewest changes needed so that the XOR of every window is zero.

## Constraints

- `1 <= k <= nums.length <= 2000`
- `0 <= nums[i] < 1024`
