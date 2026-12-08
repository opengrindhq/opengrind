## Pattern

A sorted list with holes in it. You need the position of a hole counted by value, not by index.

## Key insight

The number of missing values up to each position only grows as you move right. A count that only grows can be searched, so you can find where it reaches the target without checking every position.

## Questions that lead there

1. How many numbers are missing between two neighbours, without listing them?
2. Starting at the first value, how many numbers are missing up to position `i`?
3. As `i` moves right, does that count go up, go down, or stay in the same place?
4. If the count never goes down, where is the first position at which it reaches `k`?
5. Once you have that position, how far above the first value is the answer?

## Traps

- **Counting from 1.** Ask whether numbers below the first value belong in the upward count. Let them run `starts-high`.
- **Stopping one position short.** Ask what happens when the answer lies past the last value. Let them run `past-the-last`.

## Prerequisites

- Sorted arrays and what sorted means for a count.
- Binary search on positions, and the first position that satisfies a condition.
