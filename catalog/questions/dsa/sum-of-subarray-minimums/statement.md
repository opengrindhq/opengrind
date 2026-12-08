Take every contiguous piece of arr, which is a subarray, and find the smallest value in each piece. Pieces are told apart by where they sit, so two pieces with the same values in different places both count. Add those smallest values together over all the pieces. Because the total can be very large, return it modulo 10^9 + 7.

## Constraints
- 1 <= arr.length <= 3 * 10^4
- 1 <= arr[i] <= 3 * 10^4
