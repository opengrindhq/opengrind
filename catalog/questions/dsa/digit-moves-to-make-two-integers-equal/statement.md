You have two integers `n` and `m` with the same number of digits. You want to turn `n` into `m`, one move at a time.

One move changes one digit by 1:

- Raise a digit that is not 9 by 1.
- Lower a digit that is not 0 by 1.

The number of digits never changes, so zeros at the front stay. Lowering the first digit of 14 gives 04, which has the value 4.

The number must never be prime. That applies to `n`, to `m` and to every value in between. Zero and one are not prime.

The cost is the sum of every value the number takes, including `n` and `m`. If `n` and `m` are equal, no move is needed and the cost is `n`.

Return the least cost of turning `n` into `m`, or -1 if it cannot be done.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n, m < 10^4`
- `n` and `m` have the same number of digits.
