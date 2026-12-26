Some chips sit on a number line. The `i`-th chip is at position `position[i]`, and several chips may share a position.

You can move any chip, as many times as you like. Each move is one of these:

- Move a chip by 2, left or right. This costs `0`.
- Move a chip by 1, left or right. This costs `1`.

Return the smallest total cost to bring all the chips to one position. You choose which position.

The picture below shows the chips of the first example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= position.length <= 100`
- `1 <= position[i] <= 10^9`
