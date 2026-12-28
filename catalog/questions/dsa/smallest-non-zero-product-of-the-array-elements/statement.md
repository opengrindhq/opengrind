You are given a positive integer `p`. The array `nums` holds every integer from 1 to `2^p - 1` once. Each entry is written in binary with exactly `p` digits, with leading zeros where needed.

In one operation, choose two entries and one digit position, and swap the digits the two entries have at that position. You may do any number of operations, including none.

Multiply all the entries of the array together. Find the smallest product you can reach that is not 0.

Return that smallest product modulo `10^9 + 7`. Find the smallest product first, then take its remainder.

<figure data-figure="question"></figure>

## Constraints

- `1 <= p <= 60`
