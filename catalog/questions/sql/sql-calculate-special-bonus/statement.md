A bakery pays some of its bakers a special year-end bonus. Each row of `bakers` is one baker. No column is ever NULL.

- `baker_no` is the baker's number, a positive whole number. No two bakers share one.
- `given_name` is the baker's first name, with small and capital letters kept as they were typed.
- `weekly_wage` is what the baker earns in a week, a whole number.

A baker's bonus is their `weekly_wage` if both of these are true:

- `baker_no` is odd;
- `given_name` does not begin with a capital M. A small m at the start, or an M later in the name, does not count.

Every other baker's bonus is 0.

## Output

Two columns, `baker_no` and `bonus`. One row for each baker, including those whose bonus is 0, sorted by `baker_no` from smallest to largest.
