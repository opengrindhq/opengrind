You are given an integer array `nums`, and its contents never change. Many questions will be asked about slices of it.

Build a `NumArray` object from `nums`. Its method `sum_range(left, right)` returns the sum of the elements from index `left` to index `right`, both included.

Answer every query correctly. The object should answer each query quickly, because the same array is queried many times.

## Constraints

- `1 <= nums.length <= 10^4`
- `-10^5 <= nums[i] <= 10^5`
- `0 <= left <= right < nums.length`
- At most `10^4` calls are made to `sum_range`.
