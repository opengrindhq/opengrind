There are `n` people, numbered from `0` to `n - 1`. Each person ranks all the others, from most liked to least liked. `preferences[i]` is person `i`'s list, in that order.

The people are split into `n / 2` pairs, given as `pairs`. Each pair `[a, b]` means `a` and `b` are partners. Every person is in exactly one pair.

<figure data-figure="question"></figure>

Person `x` is unhappy when there is another person `u` such that:

- `x` ranks `u` above `x`'s partner, and
- `u` ranks `x` above `u`'s partner.

Return how many people are unhappy. A person counts once, however many people make them unhappy.

## Constraints

- `2 <= n <= 500`, and `n` is even.
- `preferences` has `n` lists. List `i` holds everyone except `i`, each exactly once.
- `pairs` has `n / 2` pairs.
