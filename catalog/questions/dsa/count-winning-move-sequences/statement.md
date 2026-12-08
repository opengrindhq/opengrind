Two players play `n` rounds of a game with three moves, coded `F`, `W` and `E`. The moves beat each other in a cycle: `F` beats `E`, `W` beats `F`, and `E` beats `W`. In each round both players show a move at the same time. The player whose move wins the round gets one point. If both players show the same move, nobody scores.

Alice's moves are given as a string `s`, where `s[i]` is her move in round `i`. Bob's moves are not given. He can choose any moves he likes, with one rule: he never shows the same move in two rounds in a row.

Bob wins if, after all rounds, his total points are strictly more than Alice's total points.

Count the move sequences Bob can play that make him win. Return the count modulo `10^9 + 7`.

## Constraints

- `1 <= s.length <= 1000`
- `s` contains only the letters `F`, `W` and `E`.
