## Check every subarray

Try every start position. From each one, add the numbers one at a time, and count each running total that is a multiple of `k`. This is simple and always right, but there are about n squared over two pieces. With 30,000 numbers that is hundreds of millions of checks, so it is too slow at the top of the limits.

## Count earlier running totals by remainder

Two running totals that leave the same remainder when divided by `k` mark a piece between them whose total is a multiple of `k`. Their difference is the piece's total, and the difference of two numbers with the same remainder is a multiple of `k`.

So walk the list once, and keep the remainder of the running total. Before the first number, the running total is 0, so count it once. For each number:

- Update the remainder of the running total.
- Add to the answer how many earlier running totals had that same remainder.
- Count this remainder as seen.

Walk through `nums = [2, -2, 2, -4]` with `k = 6`. The remainders of the running total are 0 (start), 2, 0, 2, and 4.

- Remainder 2 after the first number: no earlier 2, so add 0.
- Remainder 0 after `-2`: the start had remainder 0, so add 1. The piece is `[2, -2]`.
- Remainder 2 after the next `2`: the first number left remainder 2, so add 1. The piece is `[-2, 2]`.
- Remainder 4 after `-4`: no earlier 4, so add 0.

The answer is 2.

Time is O(n + k): one pass over the list, and a counter for each remainder. Space is O(k). Python's `%` never gives a negative result, but C, C++, Java and JavaScript can, so those versions fix the remainder first.
