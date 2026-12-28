You are given a string `s`, one math expression of single digits joined by `+` and `*`. The correct value multiplies before it adds.

You are also given a list `answers`, the values that students got for this expression. Score each answer:

- 5 points if it is the correct value.
- 2 points if it is not the correct value, but some way of putting brackets into the expression gives it.
- 0 points otherwise.

<figure data-figure="question"></figure>

Answers can repeat, and each one is scored on its own. An answer never earns both 5 and 2.

Return the total score.

## Constraints

- `3 <= s.length <= 31`
- `s` alternates digits and operators. It starts and ends with a digit, `0` to `9`, and every operator is `+` or `*`.
- `1 <= number of operators in s <= 15`
- The correct value is between `0` and `1000`.
- `1 <= answers.length <= 10^4`
- `0 <= answers[i] <= 1001`
