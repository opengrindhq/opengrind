A kingdom keeps an army of wizards in a row. The wizard at position `i` has strength `strength[i]`.

Any run of neighbouring wizards forms a group. The score of a group is the strength of its weakest member multiplied by the sum of the strengths of all its members. A group of one wizard scores its strength squared.

Return the total of the scores of every possible group, taken modulo `10^9 + 7`.

## Constraints

- `1 <= strength.length <= 10^5`
- `1 <= strength[i] <= 10^9`
