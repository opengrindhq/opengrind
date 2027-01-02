A positive integer is beautiful when its digit sum divides its digit product with no remainder. The digit sum adds all the digits, and the digit product multiplies them.

- `36` is beautiful: the sum is 9, the product is 18, and 9 divides 18.
- `45` is not: the sum is 9, the product is 20, and 9 does not divide 20.
- A number with a `0` digit has product 0. Every sum divides 0, so such a number is always beautiful.

Given `l` and `r`, return how many integers from `l` to `r` are beautiful. Both ends are part of the range.

<figure data-figure="question"></figure>

## Constraints

- `1 <= l <= r < 10^9`
