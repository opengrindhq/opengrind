Some die rolls were recorded, and `n` more rolls were lost. Every roll shows a face from 1 to 6. You know the average of all the rolls, recorded and lost together.

You get the recorded rolls as an array `rolls`, the average as `mean`, and the number of lost rolls as `n`.

<figure data-figure="question"></figure>

Return `n` values, each from 1 to 6, that make the average of all the rolls exactly `mean`. The average is never rounded. Any list that works is accepted, in any order. If no list works, return an empty list.

## Constraints

- `1 <= rolls.length, n <= 10^5`
- `1 <= rolls[i] <= 6`
- `1 <= mean <= 6`, and `mean` is a whole number
