You are given an array `arr` of `N` positive integers. Build a new array of the same length:

- For each position `i` before the last, the new value is `arr[i] ^ arr[i + 1]`. Both values are the original ones in `arr`.
- The last position keeps its own value.

Here `^` is bitwise XOR: each bit (binary digit) of the result is `1` where the two bits differ, and `0` where they are the same.

<figure data-figure="question"></figure>

Return the new array. If `arr` has one element, the new array holds just that element.

## Constraints

- `1 <= N <= 10^5`
- `1 <= arr[i] <= 10^9`
