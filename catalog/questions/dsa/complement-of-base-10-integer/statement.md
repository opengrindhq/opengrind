Every whole number has a binary form made of bits, each one a 0 or a 1. The complement of a number flips every bit of that form: each 0 becomes 1, and each 1 becomes 0. Only the bits up to the highest 1 are flipped, since no leading zeros are written. The number 0 has the binary form `0`, so its complement is 1.

For example, 9 is `1001` in binary. Flipping its bits gives `0110`, which is 6.

Given an integer `n`, return its complement.

## Constraints

- `0 <= n < 10^9`
