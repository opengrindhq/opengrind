You are given a string `digits` and an integer `base`. The string is meant to be a number written in that base.

Each character has a value, the same in every base. `0` to `9` are worth 0 to 9, and `A` to `F` are worth 10 to 15. A character can be used only when its value is smaller than `base`.

If every character can be used, return the number in ordinary base 10. If any character can't be used, return -1.

<figure data-figure="question"></figure>

## Constraints

- `1 <= base <= 16`
- `digits` has between 1 and 100,000 characters, each `0` to `9` or an uppercase `A` to `F`. It may start with zeros.
- Whenever every character can be used, the answer is between 1 and 1,000,000,000.
