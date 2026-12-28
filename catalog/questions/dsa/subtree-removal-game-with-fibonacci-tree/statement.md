A tree of order `n` is built from smaller ones:

- The tree of order 0 is empty.
- The tree of order 1 is a single node.
- For `k` of 2 or more, the tree of order `k` is a top node with the tree of order `k - 2` as its left side and the tree of order `k - 1` as its right side.

<figure data-figure="question"></figure>

Alice and Bob play on the tree of order `n`. Alice moves first, and they take turns. On a turn, a player picks any node still in the tree and deletes it, together with everything below it. The player who deletes the top node loses.

Return `true` if Alice can force a win whatever Bob does, and `false` otherwise.

## Constraints

- `1 <= n <= 10^5`
