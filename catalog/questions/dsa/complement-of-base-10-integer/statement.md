Every integer from 0 up can be written in binary, as a row of bits, each a 0 or a 1. The **complement** of a number is what you get when you flip every bit: each 0 becomes 1, and each 1 becomes 0.

Write the number with no leading zeros, so only the bits from its highest 1 down are flipped. The number 0 is written as a single `0`, so its complement is 1.

For example, 9 is `1001` in binary. Flipping its bits gives `0110`, which is 6.

Given an integer `n`, return its complement. The picture shows the first example.

<figure data-figure="question"></figure>

## Constraints

- `0 <= n < 10^9`
