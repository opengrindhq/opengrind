A long corridor has a row of seats and plants. You are given it as a string `corridor` of length `n`. Each `S` is a seat and each `P` is a plant.

<figure data-figure="question"></figure>

Room dividers already stand at the two ends. You may add more, at most one between any two neighbouring positions.

The dividers split the corridor into sections. Every section must hold exactly two seats, and any number of plants.

Two ways are different if some place between two neighbours has a divider in one way and not in the other. Return the number of ways to split the corridor, modulo `10^9 + 7`. If there is no way, return 0. A corridor with no seats has no way.

## Constraints

- `1 <= n <= 10^5`
- `corridor[i]` is either `S` or `P`.
