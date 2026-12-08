A bakery pays a special year-end bonus to some of its bakers. Each row of `bakers` is one baker.

- `baker_no` is a unique positive whole number for the baker. It is never NULL.
- `given_name` is the baker's first name, with its letters in the case they were typed. It is never NULL.
- `weekly_wage` is what the baker earns each week, as a whole number. It is never NULL.

A baker gets a bonus equal to their `weekly_wage` when `baker_no` is an odd number and `given_name` does not begin with a capital M. Every other baker gets a bonus of 0. Only an uppercase M as the first letter counts: a name that starts with a lowercase m does not begin with a capital M, and a name with an M later on does not either.

Return every baker, including the ones whose bonus is 0. Do not round anything: the bonus is a whole number, exactly as it is stored.

## Output

Two columns, `baker_no` and `bonus`. One row per baker, sorted by `baker_no` from smallest to largest.
