You get an array `arr` of positive integers and a number `target`. For positions `l` and `r` with `0 <= l <= r < arr.length`, `combine(arr, l, r)` is the bitwise AND of the values at positions `l` through `r`, both included. A range of one position gives that single value.

Pick any such range and compare its result with `target`. Return the smallest possible absolute difference between `combine(arr, l, r)` and `target`.

## Constraints

- `1 <= arr.length <= 10^5`
- `1 <= arr[i] <= 10^6`
- `0 <= target <= 10^7`
