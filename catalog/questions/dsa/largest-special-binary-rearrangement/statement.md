A binary string is balanced when it has as many `1`s as `0`s, and reading it from the left, the `1`s never fall behind the `0`s. Balanced strings are the ones this task calls good.

You are given a good string `s`. A move takes two pieces of `s` that touch, meaning the last position of the first piece comes right before the first position of the second piece. Both pieces must be good and non-empty, and the move swaps their places.

Return the largest string that can be reached by making any number of moves. Larger here means ordinary alphabetical order: compare from the left, and the string with a `1` at the first place where they differ is the larger one.

## Constraints

- `1 <= s.length <= 50`
- `s[i]` is either `0` or `1`.
- `s` is good: it is balanced, and reading it from the left the `1`s never fall behind the `0`s.
