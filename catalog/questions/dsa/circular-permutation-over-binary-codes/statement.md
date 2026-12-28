You are given two integers, `n` and `start`. Return a list of all `2^n` numbers from `0` to `2^n - 1`, each exactly once, in an order that follows these rules:

- The first number is `start`.
- Each number differs from the next one in exactly one bit of its binary form.
- The last number also differs from the first in exactly one bit.

Often more than one list fits. Return any of them.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 16`
- `0 <= start < 2^n`
