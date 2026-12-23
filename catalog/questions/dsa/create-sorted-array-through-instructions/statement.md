You are given a list of integers, `instructions`. Insert them one at a time, from left to right, into a container that keeps its numbers sorted. The container starts empty.

Each insert has a cost, worked out from the numbers already in the container:

- `low` is how many of them are strictly less than the new number.
- `high` is how many of them are strictly greater than the new number.

The insert costs the smaller of `low` and `high`. Values can repeat, and a number equal to the new one counts in neither.

<figure data-figure="question"></figure>

Return the total cost of all the inserts, modulo `10^9 + 7`.

## Constraints

- `1 <= instructions.length <= 10^5`
- `1 <= instructions[i] <= 10^5`
