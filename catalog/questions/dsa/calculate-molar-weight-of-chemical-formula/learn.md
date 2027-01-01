## Pattern

A single pass over a string, reading one unit at a time: a letter and the digit that may follow it.

## Key insight

Atoms of one element all weigh the same, so each letter adds its weight times its count. The count is 1 unless a digit follows.

## Questions that lead there

1. Show `question`. What does the 4 mean, and which letter does it belong to?
2. How many atoms of C are there, when no digit follows it?
3. If you wrote one number for each atom, how would you get the answer? Show `every-atom`, then step through it.
4. At the O, how did we know there was only one atom?
5. Look at the three boxes for H3. Is there a shorter way to add them?
6. Then what do you still need to store? Show `one-pass`, then step through it.
7. After reading a letter and its digit, where does the next step start? Why is it always a letter?
8. What happens at the last letter, when there is no next character?

## Traps

- **Counting a letter with no digit as zero atoms.** Ask: "What should C on its own weigh?" Let them run `lone-carbon`.
- **Reading past the end.** The last letter may have nothing after it. Let them run `lone-carbon` without the check: Python stops with an error.
- **Keeping one count per element and overwriting it.** H appears twice in `C2H5OH`, so the second H overwrites the count of 5. Let them run `ethanol`.
- **Adding the letter's weight first, then weight × digit as well.** The first atom is counted twice. Let them run `example-1`.

## Prerequisites

- Walking a string by position.
- Turning a digit character into a number.
