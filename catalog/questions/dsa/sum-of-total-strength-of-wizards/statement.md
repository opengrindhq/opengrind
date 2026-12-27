Wizards stand in a row. The wizard at index `i` has strength `strength[i]`. Strengths may repeat.

A run is one or more neighbouring wizards. Its score is the strength of its weakest wizard times the sum of the strengths of everyone in it. So a wizard alone scores their strength squared.

<figure data-figure="question"></figure>

Return the sum of the scores of every run. It can be very large, so return it modulo `10^9 + 7`.

Runs are told apart by position. Two runs that hold the same strengths in different places both count.

## Constraints

- `1 <= strength.length <= 10^5`
- `1 <= strength[i] <= 10^9`
