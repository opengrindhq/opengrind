You are given two strings `a` and `b` of the same length `n`, made of lowercase English letters, and an integer `k`. `a` is the start and `b` is the target. You may change `a` with two kinds of move, in any order, as many times as you like:

1. **Swap** two neighbouring characters of `a`.
2. **Raise** a bunch: pick exactly `k` neighbouring characters of `a` that are all the same letter, and replace each of them with the next letter of the alphabet. `z` can't be raised.

Return `true` if `a` can be turned into `b`, and `false` otherwise. If they are equal already, no move is needed, so return `true`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 10^5`, where `n` is the length of both `a` and `b`
- `1 <= k <= n`
- `a` and `b` contain only lowercase English letters
