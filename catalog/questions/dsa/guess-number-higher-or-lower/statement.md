A secret number, `pick`, has been chosen from 1 to `n`. Find it and return it.

You are given `n`, but not `pick`. To learn about it, call `guess(num)`, which compares your guess with the secret and returns:

- `-1` if your guess is too high (`num > pick`),
- `1` if your guess is too low (`num < pick`),
- `0` if your guess is right (`num == pick`).

<figure data-figure="question"></figure>

You may guess as often as you like, but `n` can be about two billion, so trying every number is too slow.

## Constraints

- `1 <= n <= 2^31 - 1`
- `1 <= pick <= n`
