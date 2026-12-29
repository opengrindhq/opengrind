You get a row of integers `nums`, none of them repeated, and a number `k`.

A window is `k` numbers that sit side by side in the row. To compare two windows, read both from left to right. At the first spot where they differ, the window with the bigger number is the bigger window.

<figure data-figure="question"></figure>

Return the biggest window as a list, with its numbers in the order they have in `nums`.

## Constraints

- `1 <= k <= nums.length <= 10^5`
- `-10^9 <= nums[i] <= 10^9`
- All values in `nums` are distinct.
