You are given a positive integer `prime_factors`. Build a positive integer `n` whose prime factors, counted with repeats, number at most `prime_factors`. For example, 18 has three prime factors counted with repeats: 2, 3 and 3.

A divisor of `n` is nice when it is divisible by every distinct prime that divides `n`. For example, the nice divisors of 18 are 6 and 18.

Choose `n` so that its number of nice divisors is as large as possible. Return that number of nice divisors, modulo `10^9 + 7`.

## Constraints

- `1 <= prime_factors <= 10^9`
