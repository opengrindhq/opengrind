Take a list of integers, `nums`, indexed from 0, together with a single integer `value`. One step changes a single element by `value`: you may raise any element by `value` or lower it by `value`. Steps can be repeated, and any element can be changed as many times as you like.

The MEX of an array is the smallest non-negative integer that does not appear in it.

Return the largest MEX that the array can reach after any number of steps.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= value <= 10^5`
- `-10^9 <= nums[i] <= 10^9`
