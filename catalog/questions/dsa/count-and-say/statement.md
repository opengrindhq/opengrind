Each term of a sequence describes the term before it. The first term is `"1"`.

To get the next term, read the current one aloud from left to right. Take each group of equal digits that sit next to each other, as long as the group can be. Write how many digits it has, then the digit itself.

Take `"1211"`. It is one 1, then one 2, then two 1s. Those are written `11`, `12` and `21`, so the next term is `"111221"`.

<figure data-figure="question"></figure>

Given an integer `n`, return term `n` as a string. Terms are counted from 1, so `n = 1` returns `"1"`.

## Constraints

- `1 <= n <= 30`
