You have two integers `n` and `m` with the same number of digits. Treat each one as a string of exactly that many digits, so zeros at the front still count. For example, the two-digit number 10 can become 05, which is the value 5.

One move changes one digit by 1:

- Raise a digit that is not 9 by 1.
- Lower a digit that is not 0 by 1.

The number must never be prime. That applies to the starting value, to the target and to every value in between. Zero and one are not prime.

The cost of a sequence of moves is the sum of every value the number takes, including the starting value and the final value. You may make any number of moves.

Return the least cost of turning `n` into `m`, or -1 if that cannot be done.

## Constraints

- `1 <= n, m < 10^4`
- `n` and `m` have the same number of digits.
