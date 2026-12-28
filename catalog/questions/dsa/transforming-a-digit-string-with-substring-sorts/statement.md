You have two strings `s` and `t` of the same length. Both hold only digits.

In one operation, choose a non-empty piece of `s` (a run of neighbouring characters) and sort its digits into ascending order, in place. The rest of `s` stays as it is.

Return `true` if some number of these operations, possibly none, turns `s` into `t`. Otherwise return `false`.

<figure data-figure="question"></figure>

`t` can hold other digits than `s`, or the same ones a different number of times. The answer is then `false`.

## Constraints

- `s.length == t.length`
- `1 <= s.length <= 10^5`
- `s` and `t` contain only the digits `0` to `9`
