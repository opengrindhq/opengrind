## Pattern

Build a string one digit at a time, placing a separator at fixed distances from the end.

## Key insight

The groups are fixed from the right. A dot goes in front of a digit when the number of digits from that point to the end is a multiple of three, except at the very front.

## Questions that lead there

1. If you split 1234567 into groups from the left, where does the last group land?
2. Which end is fixed, the one with the leftmost digit or the one with the rightmost digit?
3. For each digit, how many digits are still to its right?
4. When should a dot appear, and is there ever a dot before the first digit?

## Traps

- **Grouping from the left.** Ask: "Where does the single leftover digit end up?" Let them run `left-grouping-trap`.
- **A dot before the first digit.** Ask: "Does 123456 need a dot before its first digit?" Let them run `leading-dot-trap`.
- **Zero.** A zero is written as the single digit "0", with no dots. Let them run `zero`.

## Prerequisites

- Converting an integer to its digits.
- Building a string piece by piece.
