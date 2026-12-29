Alice and Bob share a game with `n` levels, numbered 0 to `n - 1`. `possible[i]` is `1` if level `i` can be cleared and `0` if it cannot.

A level marked `1` is always cleared, and earns its player 1 point. A level marked `0` is always failed, and costs its player 1 point. It makes no difference who plays it.

Alice plays the first levels, starting at level 0. Bob plays all the levels after hers. Each of them must play at least one level.

Return the fewest levels Alice can play and still finish with strictly more points than Bob. Return `-1` if no split gives her more. Scores can be negative.

The picture below shows one split of the first example. Alice has 1 point and Bob has -1, so she wins here. But she might win with fewer levels.

<figure data-figure="question"></figure>

## Constraints

- `2 <= possible.length <= 10^5`
- Each `possible[i]` is `0` or `1`.
