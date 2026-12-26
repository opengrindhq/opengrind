A row of blocks is given as a string `blocks`. Each character is `W` for a white block or `B` for a black block. In one move you paint one white block black.

Return the fewest moves needed so that some `k` blocks next to each other are all black. If the row already has `k` black blocks next to each other, return 0.

<figure data-figure="question"></figure>

## Constraints

- `1 <= blocks.length <= 100`
- Each character of `blocks` is `W` or `B`.
- `1 <= k <= blocks.length`
