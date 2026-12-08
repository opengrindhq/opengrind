A game night produced some die rolls, and a few more were lost. Every die has faces from 1 to 6. You know the average of all the rolls, the recorded ones and the lost ones together.

You get the recorded rolls as an array `rolls`, the average as `mean`, and the number of lost rolls as `n`.

Output `n` values, each from 1 to 6, that bring the average of all `m + n` rolls to exactly `mean`, where `m` is the length of `rolls`. Any valid list is acceptable. When no valid list exists, output an empty list.

Averages are computed as usual: add the values up, then divide by how many values there are. Because `mean` is a whole number, the total of all rolls must equal `mean` times `m + n`.

## Constraints

- `m == rolls.length`
- `1 <= n, m <= 10^5`
- `1 <= rolls[i], mean <= 6`
