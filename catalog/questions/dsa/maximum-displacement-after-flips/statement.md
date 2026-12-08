You start at position 0 on a lane. You are given a string `commands` made only of the letters S and R. An `S` moves you one step forward, to position plus 1. An `R` moves you one step back, to position minus 1.

You must change exactly `flips` characters of the string. Pick `flips` different positions and change each one: an `S` becomes an `R`, or an `R` becomes an `S`. Each change counts once. Then run the changed commands from position 0.

Return the largest distance from 0 that the final position can reach, over every way to make exactly `flips` changes.

## Constraints
- `1 <= commands.length <= 10^5`
- `commands` contains only `S` and `R`
- `0 <= flips <= commands.length`
