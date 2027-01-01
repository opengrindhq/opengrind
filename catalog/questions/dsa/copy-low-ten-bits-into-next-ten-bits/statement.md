You are given an integer `n` that is never negative. Number its bits from the right, so bit 0 is the lowest. Copy bits 0 to 9 into bits 10 to 19, and return the new integer.

- Bit 0 is copied to bit 10, bit 1 to bit 11, and so on up to bit 9, which is copied to bit 19.
- The copy replaces whatever bits 10 to 19 held, zeros included.
- Every other bit keeps its value.

The picture below shows the fourth example, `n = 5642949`, in binary, ten bits to a row. Bit 30 is 0 and isn't drawn. The blue bits are copied over the orange ones.

<figure data-figure="question"></figure>

## Constraints

- `0 <= n <= 2147483647`
