You have an array `arr` of chunk sweetness values and an integer `k`. Split the array into `k + 1` pieces. Each piece is a contiguous run of at least one chunk, and every chunk belongs to exactly one piece.

The sum of a piece is the total sweetness of its chunks. Your goal is to make the smallest piece sum as large as possible.

Return that largest possible value of the smallest piece sum.

## Constraints

- `1 <= arr.length <= 50000`
- `0 <= k < arr.length`
- `1 <= arr[i] <= 10000`
