You are given a positive integer `prime_factors`. Choose a positive integer `n` that has at most `prime_factors` prime factors. Repeated factors count each time: 18 is 2 × 3 × 3, so it has three.

A divisor of `n` is **nice** when every prime that divides `n` also divides it. The primes that divide 18 are 2 and 3, so its nice divisors are 6 and 18.

<figure data-figure="question"></figure>

Choose `n` so that it has as many nice divisors as possible. Return that largest count modulo `10^9 + 7`.

## Constraints

- `1 <= prime_factors <= 10^9`
