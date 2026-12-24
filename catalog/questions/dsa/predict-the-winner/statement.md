Two players play a game with `nums`, a row of non-negative integers. They take turns, and the first player moves first.

On a turn, a player takes the number at either end of what is left of the row. That number is added to the player's score. The game ends when no numbers are left.

Both players play as well as they can, each trying to finish with the highest score possible.

<figure data-figure="question"></figure>

Return `true` if the first player's final score is at least the second player's, and `false` otherwise. A tie counts as a win for the first player.

Numbers can repeat, and a number can be 0.

## Constraints

- `1 <= nums.length <= 20`
- `0 <= nums[i] <= 10^7`
