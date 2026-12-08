## Pattern

Build subsets one number at a time, and keep a count for each OR value they reach.

## Key insight

Adding a number to a subset never lowers its OR. So the largest OR is the OR of every number, and the question is how many subsets reach that total.

## Questions that lead there

1. How many non-empty subsets does a list of 16 numbers have?
2. What happens to a subset's OR when you add one more number?
3. Which subset, or subsets, could reach the largest OR?
4. Suppose you have counted the subsets of the first few numbers. What happens to those counts when the next number arrives?
5. How many different OR values can appear, if every number is below 100,000?

## Traps

- **Only numbers that add a bit.** Ask: "If a number adds nothing new, can it still be part of a subset that reaches the top?" Let them run `redundant-middle-trap`.
- **Treating equal values as one.** Ask whether two equal numbers at different positions give one subset or two. Let them run `two-equal`.
- **Assuming the full list is the only answer.** Ask what happens when two numbers are equal and both can be left out. Let them run `all-ones`.

## Prerequisites

- Bitwise OR, and how it grows when bits are added.
- Counting subsets of a small set, and why a set of n items has 2ⁿ subsets.
