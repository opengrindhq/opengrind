You are given `n`, an unsigned 32-bit integer. Write it in binary with exactly 32 digits, keeping the leading zeros. Read those digits backwards, last digit first, and return the number they make.

So the lowest bit of `n`, bit 0, becomes the highest bit of the answer, bit 31. Bit 1 becomes bit 30, and so on. The answer is an unsigned 32-bit integer too.

<figure data-figure="question"></figure>

## Constraints

- `0 <= n <= 2^32 - 1`
