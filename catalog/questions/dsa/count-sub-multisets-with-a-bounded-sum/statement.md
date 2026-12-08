You get an array `nums` and two integers `l` and `r`.

A sub-multiset is a collection of values taken from `nums`, where order does not matter. For each value `x`, the sub-multiset may use `x` anywhere from 0 up to the number of times `x` appears in `nums`. Two sub-multisets are the same when they hold each value the same number of times. The empty sub-multiset has sum 0.

Count the sub-multisets whose sum is at least `l` and at most `r`. Return the count modulo `10^9 + 7`.

## Constraints

- `1 <= nums.length <= 2 * 10^4`
- `0 <= nums[i] <= 2 * 10^4`
- The sum of `nums` is at most `2 * 10^4`
- `0 <= l <= r <= 2 * 10^4`
