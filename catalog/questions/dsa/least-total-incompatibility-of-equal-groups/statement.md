Take an array of integers `nums` and a number `k`. Split `nums` into `k` groups that all have the same size, with the rule that no group may hold two equal values.

The incompatibility of a group is its largest value minus its smallest value.

Find the split whose groups have the smallest possible total incompatibility, and return that total. If no split obeys the rule, return `-1`.

## Constraints

- `1 <= k <= nums.length <= 16`
- `nums.length` is divisible by `k`
- `1 <= nums[i] <= nums.length`
