You are given an array of integers, `arr`. A piece is a run of one or more neighbouring values. Find the smallest value in every piece, and return the sum of all those smallest values.

<figure data-figure="question"></figure>

Pieces are told apart by position, so two pieces that hold the same values in different places both count.

The sum can be very large, so return it modulo 10^9 + 7.

## Constraints
- 1 <= arr.length <= 3 * 10^4
- 1 <= arr[i] <= 3 * 10^4
