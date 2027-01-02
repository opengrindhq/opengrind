There are `n` players standing in a line, numbered `0` to `n - 1` from front to back. Player `i` has skill `skills[i]`, and no two skills are equal.

In each game, the two players at the front of the line play each other. The one with the higher skill wins and stands at the front. The loser goes to the back of the line.

The competition ends as soon as one player has won `k` games in a row. Return that player's number.

<figure data-figure="question"></figure>

## Constraints

- `n == skills.length`
- `2 <= n <= 10^5`
- `1 <= k <= 10^9`
- `1 <= skills[i] <= 10^6`
- All values in `skills` are different.
