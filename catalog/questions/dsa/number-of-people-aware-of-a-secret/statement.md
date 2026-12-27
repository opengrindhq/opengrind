On day 1, one person learns a secret. The secret then spreads by these rules:

- A person who learns it on day `d` tells one new person on each day from `d + delay` to `d + forget - 1`, both included.
- On day `d + forget` that person forgets it. They tell nobody on that day or later.
- Nobody is told twice. Everyone who learns the secret follows the same rules.

Return how many people still hold the secret at the end of day `n`, modulo `10^9 + 7`. Someone who forgets it on day `n` no longer holds it.

The picture shows the first two people of the fourth example, where `n = 7`, `delay = 2` and `forget = 5`.

<figure data-figure="question"></figure>

## Constraints

- `2 <= n <= 1000`
- `1 <= delay < forget <= n`
