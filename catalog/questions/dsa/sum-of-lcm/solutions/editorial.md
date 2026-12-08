## Check each i against the multiples of n

For each `i`, try `n`, `2n`, `3n` and so on until `i` divides one of them. That multiple is the least common multiple. The search always ends by `k = i`, so the work is O(n^2) in the worst case, with O(1) space. It gives the right answer and is the natural first idea, but it does far more checks than the later approaches need.

## Use the gcd of each term

The least common multiple of `i` and `n` is `i` times `n`, divided by their gcd. One gcd call per term gives every value directly. The loop is O(n log n) time and O(1) space. It passes every test here, but it still visits every `i`.

## Group by the gcd and count over divisors

Group the values of `i` by `g = gcd(i, n)`, and write `i = g * k`. Then `k` runs over the numbers from 1 to `m = n / g` that share no factor with `m`, and each least common multiple is `k * n`. Adding over all groups gives `n` times the sum, over every divisor `m` of `n`, of the numbers from 1 to `m` that share no factor with `m`.

For `m = 1` that sum is 1. For `m` above 1 the numbers pair up as `k` and `m - k`, so their sum is `m` times the totient of `m`, divided by 2. Divisors also pair up, so the scan only needs to reach the square root of `n`. Time is O(sqrt(n) times the number of divisors), space O(1).

Walkthrough on `n = 4`. The divisors are 1, 2 and 4. Their sums are 1 (for 1), 1 (for 2, the number 1 alone) and 4 (for 4, the numbers 1 and 3). They add to 6, and 6 times 4 is 24, which matches 4, 4, 12 and 4.
