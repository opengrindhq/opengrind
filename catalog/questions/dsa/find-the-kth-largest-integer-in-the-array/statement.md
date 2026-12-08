You are given `nums`, a list of strings. Each string is a whole number written in digits, with no leading zeros, except that `"0"` is itself a valid number. The numbers can be far larger than any built-in integer type, so compare them as digit strings.

Return the `k`-th largest number in `nums`, as its original string. Equal numbers each take their own place: if `nums` holds two copies of the largest value, the second copy is the second largest.

## Constraints

- `1 <= k <= nums.length <= 10^4`
- `1 <= nums[i].length <= 100`
- `nums[i]` contains only the digits `0` to `9`, with no leading zeros except `"0"` itself
