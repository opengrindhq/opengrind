Divide the integer `dividend` by the integer `divisor` and return the quotient. Do not use multiplication, division or remainder operators.

<figure data-figure="question"></figure>

The quotient rounds toward zero: any fraction is dropped. So 100 divided by -7 gives -14, and -7 divided by 2 gives -3.

The answer must fit a 32-bit signed integer. If the true quotient is larger than 2^31 - 1, return 2^31 - 1. If it is smaller than -2^31, return -2^31.

## Constraints

- `-2^31 <= dividend <= 2^31 - 1`
- `-2^31 <= divisor <= 2^31 - 1`
- `divisor != 0`
