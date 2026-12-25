You are given `nums`, a list of strings. Each string is a whole number written in digits. A number can have up to 100 digits, far more than a built-in integer type holds in most languages.

Return the `k`-th largest number in `nums`, as the string it was given as.

Equal numbers each take their own place. If the largest number appears twice, the first copy is the largest and the second copy is the second largest.

<figure data-figure="question"></figure>

## Constraints

- `1 <= k <= nums.length <= 10^4`
- `1 <= nums[i].length <= 100`
- `nums[i]` contains only the digits `0` to `9`, with no leading zeros except the number `"0"` itself
