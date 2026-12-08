A long corridor has a row of seats and plants. You are given a string `corridor` of length `n`, where each `S` is a seat and each `P` is a plant.

Two room dividers already stand at the two ends of the corridor. You may add more dividers. Between any two neighbouring positions, at most one new divider can go.

Split the corridor into sections with the dividers. Every section must hold exactly two seats, and any number of plants. Two ways differ if some gap has a divider in one way and not in the other.

Return the number of ways to split the corridor. Give the count modulo 10^9 + 7. When no split exists, the answer is 0, and a corridor with no seats has no split.

## Constraints

- `1 <= n <= 10^5`
- `corridor[i]` is either `S` or `P`.
