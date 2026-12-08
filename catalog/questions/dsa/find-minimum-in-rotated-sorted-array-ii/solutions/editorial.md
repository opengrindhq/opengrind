## Scan every value

Keep the smallest value seen so far, and look at each value once. This is always correct, and it takes O(n) time and O(1) space. But it reads the whole list even when the answer is near the middle.

## Shrink the range from both ends

The list is sorted and then rotated, so it has one drop: the place where a larger value is followed by the smallest one. The minimum sits right after that drop, or at the front if the list was rotated all the way round. Keep two indices, `lo` and `hi`, so that the minimum is always inside them. Compare the middle with the value at `hi`:

- If the middle is smaller, the drop is at the middle or to its left. Move `hi` to the middle.
- If the middle is bigger, the drop is to its right. Move `lo` past the middle.
- If they are equal, the drop could be on either side. Move `hi` down by one. The value at `hi` is equal to the middle, so the minimum is never lost.

Take `nums = [4, 5, 1, 2, 3]`. Here `lo` and `hi` start at 0 and 4.

| lo | hi | mid | nums[mid] vs nums[hi] | Move |
|---|---|---|---|---|
| 0 | 4 | 2 | 1 is smaller than 3 | hi = 2 |
| 0 | 2 | 1 | 5 is bigger than 1 | lo = 2 |
| 2 | 2 | | the range is one value | stop, answer nums[2] = 1 |

Each step with distinct values halves the range, so the time is O(log n). When many values are equal, the equal case moves `hi` by only one, so the worst case is O(n). The list `1, 1, 1, 0, 1` shows why the equal case must shrink by one and not split the range.
