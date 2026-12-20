You are given `n`, an unsigned 32-bit value: a whole number from 0 up to 2^32 - 1. Write `n` in binary with exactly 32 digits, keeping its leading zeros. Read those 32 digits in the opposite order, last digit first, and return the number they make.

So bit 0 of `n`, its lowest, becomes bit 31 of the answer, its highest; bit 1 becomes bit 30, and so on. The answer is also an unsigned 32-bit value.

<figure data-figure="question"></figure>

## Constraints

- `0 <= n <= 2^32 - 1`
