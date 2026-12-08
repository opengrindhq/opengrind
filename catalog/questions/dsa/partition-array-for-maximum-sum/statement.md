You are given an integer array `arr` and an integer `k`. Split `arr` into consecutive pieces, where each piece holds at most `k` elements.

Once the array is split, every element of a piece is replaced by the largest value in that piece. Choose the split that makes the total sum of the array as large as possible.

Return that largest total. The result can be larger than a 32-bit integer.

## Constraints

- `1 <= arr.length <= 500`
- `0 <= arr[i] <= 10^9`
- `1 <= k <= arr.length`
