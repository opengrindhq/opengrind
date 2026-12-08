Given two integers `n` and `start`, return a list of all the numbers from `0` to `2^n - 1`, each used exactly once, so that:

- the first number in the list is `start`;
- any two numbers next to each other in the list differ in exactly one bit of their binary form;
- the first number and the last number also differ in exactly one bit.

Several different lists can be correct. Return any one of them.

## Constraints

- `1 <= n <= 16`
- `0 <= start < 2^n`
