Given an integer `n`, turn it into 0 by flipping its bits, one bit per move. Bit 0 is the rightmost bit of `n` in binary. A move is one of these:

- Flip bit 0. This is always allowed.
- Flip bit `i`, for some `i` of 1 or more. This is allowed only when bit `i - 1` is 1 and every bit to the right of bit `i - 1` is 0.

A flip turns a 0 into a 1, or a 1 into a 0. In the picture below, the tinted bits are the ones that may flip now.

<figure data-figure="question"></figure>

Return the fewest moves that turn `n` into 0. If `n` is already 0, return 0.

## Constraints

- `0 <= n <= 10^9`
