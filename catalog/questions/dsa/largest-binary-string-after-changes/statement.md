You are given a string `binary`, made only of the characters `0` and `1`.

You may make two moves, in any order and as many times as you like. Each one changes two characters that stand side by side:

- Replace a `00` pair with `10`.
- Replace a `10` pair with `01`.

<figure data-figure="question"></figure>

Return the largest string you can reach. You may also make no move at all. The length never changes, so the larger of two strings is the one with the greater binary value.

## Constraints

- `1 <= binary.length <= 10^5`
- `binary` contains only `0` and `1`.
