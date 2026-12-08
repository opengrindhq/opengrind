## Scan for the first drop

Walk from left to right and find the first index `i` where `nums[i] > nums[i + 1]`. Every element before it is smaller than its right neighbour, so the array is climbing up to `i`. Then `nums[i]` is larger than its right neighbour and than its left one, so it is a peak. If the array never drops, it keeps climbing, so the last index is the peak.

This is correct and uses O(n) time and O(1) space. It reads the whole array in the worst case, though, and the statement asks for O(log n).

## Halve the range towards the climb

Keep two indices, `lo` and `hi`, with a peak known to lie between them. Start with the whole array. Look at the middle element `mid` and the element after it:

- If `nums[mid] < nums[mid + 1]`, the array climbs at `mid`. Going up cannot stop before a peak, so a peak lies to the right. Move `lo` to `mid + 1`.
- Otherwise the array falls at `mid`. Then `mid` is a peak, or a peak lies to its left. Move `hi` to `mid`.

Each step halves the range, so the loop runs about log₂ n times. The answer is `lo` once the range is a single index: O(log n) time, O(1) space.

Walk through `nums = [5, 3, 8, 6]`. The range starts at `[0, 3]`, with `mid = 1`. The array climbs there (3 < 8), so `lo` becomes 2. The range is `[2, 3]`, with `mid = 2`. The array falls there (8 > 6), so `hi` becomes 2. The range is one index, so the answer is 2.
