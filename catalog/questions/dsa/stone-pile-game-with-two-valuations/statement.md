Alice and Bob play a game with a pile of `n` stones. They take turns, and Alice goes first. On a turn, a player takes one stone from the pile and scores points for it. The game ends when the pile is empty.

Each stone has two values. `alice_values[i]` is how many points Alice scores for stone `i`, and `bob_values[i]` is how many points Bob scores for it. Each player only scores with their own value. Both players know both lists of values, and both play as well as they can, each trying to finish with more points than the other.

Return `1` if Alice finishes with more points, `-1` if Bob does, and `0` if they finish level.

## Constraints

- `n == alice_values.length == bob_values.length`
- `1 <= n <= 10^5`
- `1 <= alice_values[i], bob_values[i] <= 100`
