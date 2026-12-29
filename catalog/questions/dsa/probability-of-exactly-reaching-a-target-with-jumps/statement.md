A token starts at coordinate `0` on a number line and keeps jumping forward. Each jump moves it by `2` with probability `p` percent, and by `3` otherwise. Every jump is chosen on its own, whatever came before.

The token may land exactly on coordinate `n` at some point, or it may jump over it. Return `1` if the chance that it lands on `n` is more than `x` percent, and `0` if not. A chance of exactly `x` percent gives `0`.

<figure data-figure="question"></figure>

No test is so close that rounding in double-precision numbers would change its answer.

## Constraints

- `1 <= n <= 100000`
- `0 <= p <= 100`
- `0 <= x <= 100`
- `n`, `p` and `x` are integers.
