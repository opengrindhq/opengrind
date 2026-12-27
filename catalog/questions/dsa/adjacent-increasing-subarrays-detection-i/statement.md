You get a list of integers, `nums`, and a window size, `k`. A window is any `k` neighbouring values.

A window rises when every value in it, after the first, is larger than the value before it. Equal neighbours do not count as rising. A window of one value always rises.

<figure data-figure="question"></figure>

Return true if there are two windows, one right after the other, that both rise. If the first starts at index `a`, the second starts at index `a + k`. Otherwise return false.

## Constraints

- `2 <= nums.length <= 100`
- `1 <= k <= nums.length / 2`
- `-1000 <= nums[i] <= 1000`
