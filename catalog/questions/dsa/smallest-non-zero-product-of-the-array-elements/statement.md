Take a positive integer `p`. Write every whole number from 1 up to `2^p - 1` in binary, using exactly `p` digits and leading zeros where needed. These numbers form an array `nums`, with one entry per number.

In one operation, choose two entries `x` and `y` and one digit position. Swap the digits at that position between `x` and `y`. Every entry keeps its `p` digits. You may do any number of operations.

Find the smallest product of the entries that you can reach, counting only arrays where every entry is still at least 1, so the product is never 0.

Return that smallest product modulo `10^9 + 7`. Take the modulo only once, at the very end.

## Constraints

- `1 <= p <= 60`
