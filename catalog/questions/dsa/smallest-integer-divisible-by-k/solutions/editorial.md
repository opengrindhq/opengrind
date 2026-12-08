## Grow the number

Build the repunits one at a time, `1`, `11`, `111`, and so on, and test each for divisibility by `k`. Stop at the first one that divides. The answer, if there is one, has at most `k` digits, so the loop is finite. Each step works on a number with up to `k` digits, so the total work is about `k` squared digit operations: O(k²) time, O(k) space. For `k` near 100,000 that is billions of digit operations.

## Walk the remainders

Only the value of each repunit modulo `k` matters, and the next repunit is the previous one times 10 plus 1. So keep a small running value, update it each length, and return the length at the first zero.

Why `k` lengths are enough: after each length, the running value is one of `k` possible values. If none of the first `k` lengths gives zero, the values must repeat, and from then on they cycle without ever reaching zero. So the loop can stop at `k` and return -1.

Take `k = 7`. The running value after each length is:

| Length | Repunit | Value mod 7 |
|---|---|---|
| 1 | 1 | 1 |
| 2 | 11 | 4 |
| 3 | 111 | 6 |
| 4 | 1111 | 5 |
| 5 | 11111 | 2 |
| 6 | 111111 | 0 |

The first zero is at length 6, so the answer is 6.

The walk does one constant-time update per length, so O(k) time and O(1) space.
