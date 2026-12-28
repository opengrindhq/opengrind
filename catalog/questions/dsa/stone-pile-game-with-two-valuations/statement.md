Alice and Bob play a game with a pile of `n` stones. They take turns, and Alice goes first. On a turn, a player takes any one stone left in the pile and scores points for it. The game ends when the pile is empty.

Each stone has two values. If Alice takes stone `i`, she scores `alice_values[i]`. If Bob takes it, he scores `bob_values[i]`.

<figure data-figure="question"></figure>

Both players know all the values, and both play as well as they can to finish with more points than the other.

Return `1` if Alice finishes with more points, `-1` if Bob does, and `0` if they finish level.

## Constraints

- `n == alice_values.length == bob_values.length`
- `1 <= n <= 10^5`
- `1 <= alice_values[i], bob_values[i] <= 100`
