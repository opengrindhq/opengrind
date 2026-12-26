## Pattern

Greedy: walk from the right, carrying one limit that the next number must fit under.

## Key insight

A number over the limit needs `x / limit` pieces, rounded up. Cut it evenly, so its smallest piece is as large as possible. That piece is the limit for the number on its left, and a larger limit never costs more.

## Questions that lead there

1. Show `question`. How many pieces does one number become after one operation, after two, after three?
2. Which number in the array never needs a cut? Why?
3. What does that number tell you about the one before it?
4. A number is already at or under the limit. Do you cut it, and what is the limit afterwards?
5. A number is over the limit. How could you find the fewest pieces with no cleverness? Show `try-counts`, then step through it.
6. How many tries is that for a billion under a limit of 1?
7. Can one division give you the same count? Which way do you round?
8. Two cuts use the same number of pieces. Which one is better for the number on the left? Show `even-cut` one stage at a time.
9. Would paying for one more piece ever make the smallest piece larger?
10. Now put it together. Show `walk`, then step through it, asking for the new limit before each step.

## Traps

- **Rounding the piece count down.** Ask: "Do all the pieces fit under the limit?" Let them run `floor-trap`.
- **Keeping the whole number as the limit after a cut.** Ask: "Which piece touches the number on the left?" Let them run `keep-trap`.
- **Filling pieces up to the limit and leaving a scrap.** Ask how large the smallest piece is, and what it costs the number on the left. Let them run `example-4`.
- **Keeping the total in 32 bits.** Ask how large the total gets when several huge numbers each stand before a 1. Let them run `overflow-sum`.

## Prerequisites

- Integer division, and rounding it up without decimals.
- A single pass over an array, in either direction.
