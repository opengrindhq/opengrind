Given an integer `n`, write it in base `-2`, as a string of the digits `0` and `1`.

Count the places from the right, starting at 0. A `1` in place `k` adds `(-2)^k`, and a `0` adds nothing. So from the right, the places are worth 1, -2, 4, -8, 16 and so on.

For example, `"101"` stands for `4 + 1`, which is 5.

Every `n` from 0 up has exactly one such string with no zeros at the front. Return it. Zero itself is written `"0"`.

<figure data-figure="question"></figure>

## Constraints

- `0 <= n <= 10^9`
