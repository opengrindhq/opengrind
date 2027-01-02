You start at position 0 on a straight lane. The string `commands` holds only the letters S and R. An `S` moves you one step forward, adding 1 to your position. An `R` moves you one step back, subtracting 1.

Before you walk, you must flip exactly `flips` of the commands. Pick that many different positions in the string. At each one, an `S` becomes an `R`, or an `R` becomes an `S`.

<figure data-figure="question"></figure>

Return the largest distance from 0 at which the walk can end. Only the final position counts, and it may be on either side of 0.

## Constraints

- `1 <= commands.length <= 10^5`
- `commands` contains only `S` and `R`
- `0 <= flips <= commands.length`
