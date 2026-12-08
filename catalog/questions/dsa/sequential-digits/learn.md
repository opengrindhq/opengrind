## Pattern

Build the answers from their structure instead of testing every number in a range.

## Key insight

A sequential number is fixed by its first digit and its length. There are only 45 of them, so the size of the range does not matter.

## Questions that lead there

1. How many numbers sit between low and high at the top limit? Would you check each one?
2. Take a number like 234. Once you know the first digit, what decides the rest?
3. How many numbers of each length can you make that way? Which length is the longest you can reach?
4. If you build them all, can you tell the order without sorting?

## Traps

- **Excluding high.** Ask whether high is allowed in the answer. Let them run `high-is-sequential`.
- **Sorting by first digit.** Ask whether a five-digit number can come before a four-digit one. Let them run `mixed-lengths`.
- **Running past 9.** Ask what the digit after 9 would be. Let them run `wrap-past-nine`.

## Prerequisites

- Place value: building a number from its digits.
- Loops over a fixed, small set of candidates.
