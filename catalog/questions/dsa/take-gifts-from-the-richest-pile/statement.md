You have some piles of gifts. `gifts[i]` is the number of gifts in pile `i`, and piles can be the same size.

Each second, do this:

1. Pick the biggest pile. If several piles tie for the biggest, pick any of them.
2. Replace its size with the square root of that size, rounded down. The rest of its gifts are taken away.

A pile can be picked more than once. Return the total number of gifts left in all the piles after `k` seconds.

The picture below shows the piles of the fourth example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= gifts.length <= 10^3`
- `1 <= gifts[i] <= 10^9`
- `1 <= k <= 10^3`
