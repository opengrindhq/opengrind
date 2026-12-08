## Pattern

A single pass that cuts a sorted list into pieces wherever a rule breaks.

## Key insight

In a sorted list of distinct numbers, a piece ends exactly where the next number is not one more than the current one. You only need the start of the open piece; the end is the number you are looking at.

## Questions that lead there

1. Which pairs of neighbouring numbers belong in the same block?
2. Where in the list does a block end? Find the break.
3. What do you have to remember about the block while you walk the list?
4. What happens to the last number in the list? Does it have a next number to compare with?
5. How do you write a block of one number differently from a longer block?

## Traps

- **Measuring from the first number.** Ask what the first number has to do with whether the third number belongs. Let them run `run-of-three`.
- **Arrow on a single number.** Ask how the list should look for one number. Let them run `lone-number`.
- **Subtracting neighbours in 32 bits.** Ask what the gap between the smallest and largest 32-bit values does to a 32-bit integer. Let them run `full-range-ends`.

## Prerequisites

- Walking a list with an index and a loop.
- Building strings from numbers.
