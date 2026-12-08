On day 1, one person learns a secret. Everyone who learns it follows the same rules, and every person who hears it hears it for the first time.

- A person who learns the secret on day `d` tells one new person on each day from `d + delay` up to and including `d + forget - 1`.
- On day `d + forget`, that person forgets the secret. They tell nobody on that day or on any later day.

A person still holds the secret after day `n` unless they forgot it on or before day `n`. Given `n`, `delay` and `forget`, return how many people hold the secret once day `n` has ended, modulo `10^9 + 7`.

## Constraints

- `2 <= n <= 1000`
- `1 <= delay < forget <= n`
