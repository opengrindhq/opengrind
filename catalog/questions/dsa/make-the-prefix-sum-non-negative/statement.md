You are given an array of integers `nums`, indexed from 0. A move takes one element out of its place and appends it at the far right. The other elements keep their relative order.

Find the smallest count of such moves that leaves every running total non-negative. The running total at index `i` adds up `nums[0]` through `nums[i]`.

## Constraints

- `1 <= nums.length <= 10^5`
- `-10^9 <= nums[i] <= 10^9`
- The sum of all elements is at least 0, so an answer always exists.