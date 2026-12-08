Take the number n and write it in binary. Number its bits from the least significant end, so the lowest bit is position 1, which is odd, the next bit is position 2, which is even, and so on.

Each bit at an even position swaps places with the bit directly below it, at the next lower position. Every pair swaps once, so the odd-positioned bits move up to fill the gaps.

Return the number that results.

## Constraints

- `1 <= n <= 10^9`
