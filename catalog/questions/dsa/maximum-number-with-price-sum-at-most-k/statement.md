Every whole number has a price. Write the number in binary and number its bits from 1, starting at the least significant bit (the rightmost one). The price of a number is how many of the bits at positions `x`, `2x`, `3x` and so on are set to 1.

The accumulated price of `num` is the total of the prices of 1, 2, 3, up to `num`.

A number is cheap when its accumulated price is at most `k`.

Given `k` and `x`, return the greatest cheap number.

## Constraints

- `1 <= k <= 10^15`
- `1 <= x <= 8`
