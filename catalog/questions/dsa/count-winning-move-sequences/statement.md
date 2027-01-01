Alice and Bob play `n` rounds of a game with three moves: `F`, `W` and `E`. `F` beats `E`, `W` beats `F`, and `E` beats `W`.

In each round, both show one move at the same time. The player whose move beats the other's gets one point. If they show the same move, nobody gets a point.

You are given Alice's moves as a string `s`, where `s[i]` is her move in round `i`, counting from 0. Bob can choose any moves, with one rule: he never shows the same move in two rounds in a row.

Bob wins if he has strictly more points than Alice after all `n` rounds.

<figure data-figure="question"></figure>

Count the different sequences of `n` moves that make Bob win. The count can be huge, so return it modulo `10^9 + 7`.

## Constraints

- `1 <= s.length <= 1000`
- `s` contains only the letters `F`, `W` and `E`.
