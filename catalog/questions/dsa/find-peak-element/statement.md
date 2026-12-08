An element is a peak when it is strictly larger than the element before it and the element after it. The cell before the first element and the cell after the last element count as smaller than any number, so an end element is a peak when it is larger than its one neighbour.

Given a 0-indexed array of integers `nums`, return the index of any peak. If the array has several peaks, any one of their indices is accepted.

Your method has to finish in O(log n) time, so scanning every element is not enough.

## Constraints

- `1 <= nums.length <= 1000`
- `-2^31 <= nums[i] <= 2^31 - 1`
- `nums[i] != nums[i + 1]` for all valid `i`.
