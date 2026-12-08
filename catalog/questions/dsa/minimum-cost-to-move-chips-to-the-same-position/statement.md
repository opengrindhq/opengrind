There are several chips placed at whole-number positions along a number line, with the position of the `i`-th chip given by `position[i]`. Multiple chips may occupy the exact same position.

You want to shift all chips so that they end up on one shared position. Shifting a single chip works as follows:
- Moving a chip two units to the left or right (`+2` or `-2`) costs `0`.
- Moving a chip one unit to the left or right (`+1` or `-1`) costs `1`.

Calculate the minimum total cost required to bring every chip to the same position.

## Constraints

- `1 <= position.length <= 100`
- `1 <= position[i] <= 10^9`
