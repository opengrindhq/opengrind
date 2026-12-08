A teacher wrote one math expression on the board. It is made of single digits, `0` to `9`, joined by `+` and `*`. The students worked out its value by these rules:

- Multiplication is done before addition.
- Within each kind of operator, work from left to right.

Each student's answer is an entry in `answers`. Score every answer like this:

- 5 points if it equals the value the rules above give.
- 2 points if it does not, but it can be made by applying the operators in some other order with ordinary arithmetic. Any way of grouping the operands with brackets counts as another order.
- 0 points otherwise.

Return the total of all the scores.

## Constraints

- `3 <= s.length <= 31`
- `s` alternates digits and operators, so it is a valid expression of single digits, using only `0` to `9`, `+` and `*`.
- `1 <= number of operators in s <= 15`
- The value the rules above give is between `0` and `1000`.
- `1 <= answers.length <= 10^4`
- `0 <= answers[i] <= 1000`
