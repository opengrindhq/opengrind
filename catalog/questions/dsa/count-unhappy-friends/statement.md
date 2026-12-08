There are `n` people numbered from `0` to `n - 1`. Each person ranks all the others from most preferred to least preferred. `preferences[i]` lists everyone except `i`, in that order.

The people are split into `n / 2` pairs, given as `pairs`. Each pair `[a, b]` means `a` and `b` are partners, and every person is in exactly one pair.

Person `x` is unhappy when there is another person `u` such that:

- `x` ranks `u` above `x`'s partner, and
- `u` ranks `x` above `u`'s partner.

Return how many people are unhappy.

## Constraints

- `2 <= n <= 500`, and `n` is even.
- `preferences` has `n` lists. Each list holds the other `n - 1` people exactly once.
- `pairs` has `n / 2` pairs, and every person appears in exactly one pair.
