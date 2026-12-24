Your friend writes down a secret string of digits. You guess with a string of the same length, `guess`. Work out the hint your friend should give for that guess. It holds two counts:

- **Bulls:** positions where `guess` and `secret` hold the same digit.
- **Cows:** other digits of the guess that pair with an equal digit at a different position in the secret.

Each digit of the secret can be used once, for a bull or for a cow. Bulls are counted first. Then as many cows are counted as can be paired from what is left. Either string may repeat digits or start with `0`.

<figure data-figure="question"></figure>

Return the hint as a string shaped like `xAyB`, where `x` is the number of bulls and `y` the number of cows. A count of zero is still written, as in `0A0B`.

## Constraints

- `1 <= secret.length <= 1000`
- `guess.length == secret.length`
- `secret` and `guess` contain only the digits `0` to `9`
