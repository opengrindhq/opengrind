You are given an array of integers `nums`. Handle two kinds of request, mixed in any order:

- Change the value at one position.
- Find the sum of the values from one position to another, both included.

Implement the class `NumArray`:

- `NumArray(nums)` stores the array.
- `update(index, val)` sets the value at `index` to `val`.
- `sum_range(left, right)` returns the sum of the values from `left` through `right`, where `left <= right`.

## Constraints

- `1 <= nums.length <= 3 * 10^4`
- `-100 <= nums[i] <= 100`
- `0 <= index < nums.length`
- `-100 <= val <= 100`
- `0 <= left <= right < nums.length`
- At most `3 * 10^4` calls will be made to `update` and `sum_range`.
