There are `n` friends in a circle, numbered 1 to `n` clockwise. After friend `n` comes friend 1.

They play in rounds. The first round starts at friend 1.

- Count `k` friends clockwise. The friend the round starts at is the first one counted. Friends who have left are not counted. The count can go round more than once, so the same friend may be counted again.
- The last friend counted leaves the circle.
- The next round starts at the next friend clockwise who is still in the circle.

The game ends when one friend is left. With `n = 1`, that is friend 1, and no round is played.

<figure data-figure="question"></figure>

Return the number of the friend who is left.

## Constraints

- `1 <= k <= n <= 500`
