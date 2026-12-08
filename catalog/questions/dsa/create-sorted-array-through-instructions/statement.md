You are given an array `instructions`. Build a sorted container by inserting its numbers one at a time, from left to right. The container starts empty.

Before each insert, look at the numbers already in the container:

- `low` is how many of them are strictly less than the new number.
- `high` is how many of them are strictly greater than the new number.

The insert costs the smaller of `low` and `high`.

Return the total cost of all the inserts, modulo `10^9 + 7`.

## Constraints

- `1 <= instructions.length <= 10^5`
- `1 <= instructions[i] <= 10^5`
