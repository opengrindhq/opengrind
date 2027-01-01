## Pattern

Turn the number into text, then walk it once with a set of the digits already seen.

## Key insight

Nine digits, none of them 0 and none repeated, must be 1 to 9 exactly once each. There are only nine such digits, so none can be missing.

## Questions that lead there

1. Show `question`. What are the two missing numbers, and what do all three make when you join them?
2. How would you check the rule word for word, one digit at a time? Show `count-each`, then step through it.
3. How many times does that read the same nine characters?
4. Suppose each digit from 1 to 9 has one box. Walking the joined number once, what does each digit do? Show `fill-boxes`, then step through it.
5. At the end, nine digits took nine different boxes. Can any box be empty?
6. What are the ways a digit can fail to get a box? Show `box-taken`, then `no-box`.
7. The argument needs exactly nine digits. When are there more? Show `too-long`, then step through it.
8. How much work is this for the largest `n`?

## Traps

- **Forgetting the 0.** Ask: "All nine digits are different. Which digit could still be wrong?" Let them run `zero-replaces-nine`.
- **Never checking for repeats.** Nine digits with no 0 can still repeat one. Let them run `repeat-digits-trap`.
- **Counting different digits but not the length.** A longer number can hold all nine digits and still repeat some. Let them run `extra-digits-trap`.
- **Adding up the digits.** The digits 1 to 9 add up to 45, but so do other groups of nine digits. Let them run `typical-186`.

## Prerequisites

- Turning a number into text and joining texts.
- A set: adding a value and asking whether it is there.
