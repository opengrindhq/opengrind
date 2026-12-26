Turn a number upside down by reading its digits in reverse order and turning each digit. Only some digits can be turned:

- `0`, `1` and `8` look the same when turned.
- `6` turns into `9`, and `9` turns into `6`.
- `2`, `3`, `4`, `5` and `7` cannot be turned at all.

<figure data-figure="question"></figure>

A number is *confusing* when every one of its digits can be turned, and the turned number is different from the original. Leading zeros in the turned number are dropped, so `10` turns into `01`, which is `1`, and that is different from `10`.

Given `n`, return how many confusing numbers there are from `1` to `n`, inclusive. The count can be `0`.

## Constraints

- `1 <= n <= 10^9`
