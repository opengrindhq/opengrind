## Pattern

Count the steps by thinking about each value's own path, instead of simulating the whole process.

## Key insight

A value can only drop to the next distinct value below it. So the moves for a value are the number of distinct values beneath it, and repeats cost nothing extra.

## Questions that lead there

1. What does one move actually change in the array?
2. For one value near the top, what does its path downwards look like?
3. Which values does it have to stop at on the way?
4. Do two equal values need separate stops?
5. If the values are sorted, how can you count the stops for each one in one pass?

## Traps

- **Counting repeats as levels.** Let them run `repeat-not-a-level`.
- **Counting one move per value.** Let them run `three-levels`, where a value has to pass through several levels.

## Prerequisites

- Sorting an array.
- Keeping a running count while walking through sorted data.
