You are given an integer `n`. Return a list of all `2^n` numbers from `0` to `2^n - 1`, each exactly once, in an order that follows these rules:

- The first number is `0`.
- Each number differs from the next one in exactly one bit of its binary form.
- The last number also differs from the first in exactly one bit.

Such a list is called an n-bit Gray code. Often more than one list fits. Return any of them.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 16`
