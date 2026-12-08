## Pattern

Count groups where each choice only depends on the one before it, in lines that are split by remainder.

## Key insight

Only numbers exactly k apart clash. Split the numbers into groups by remainder when divided by k, and each group becomes a line of possible clashes. Along a line, each choice depends only on the previous value, so the count can be carried forward and the lines multiplied together.

## Questions that lead there

1. How many subsets are there for 18 numbers? Which of them could you rule out without checking pairs?
2. For a number `x`, which other numbers could clash with it?
3. If two numbers have the same remainder but are 4 apart with k equal to 2, do they clash?
4. Inside one group, when you go up one value at a time, what does the last value decide about the next one?
5. What does a value with three copies add to the count?

## Traps

- **Treating a repeated value as one choice.** Ask: "If the number 2 is in the array twice, how many non-empty groups can you pick from its two positions?" Let them run `duplicate-trap`.
- **Clashing with any value that has the same remainder.** Ask whether two values 4 apart clash when k is 2. Let them run `gap-trap`.

## Prerequisites

- Recursion and counting subsets.
- Grouping values by a key such as a remainder.
- Carrying two running totals along a list.
