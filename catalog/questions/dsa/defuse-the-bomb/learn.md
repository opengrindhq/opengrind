## Pattern

A sliding window of fixed size, `|k|` numbers long, that goes round a circle one position at a time.

## Key insight

The runs of two neighbouring positions differ in only two numbers: one joins and one leaves. So each total follows from the one before with one addition and one subtraction. The sign of the key only decides where the first run starts.

## Questions that lead there

1. Show `question`. With a key of 2, which numbers does position 0 add up?
2. Which numbers does position 3 add up? What comes after the last position?
3. How would you fill the whole new list with no cleverness at all? Show `every-run`, then step through it.
4. How many times is each number read? What would that be with a key of 99?
5. Compare two rows of the grid, one above the other. Which numbers are different?
6. You know the total for position 0. How do you get the total for position 1? Show `slide`, then step through it.
7. Why can no total go wrong once the first one is right?
8. Now the key is negative. Where does the run for position 0 start? Show `slide-back`, then step through it.
9. What if a run stopped at the last position? Show `no-wrap-run`, then step through it.
10. What if the code used only the size of the key? Show `sign-ignored`, then step through it.
11. What should a key of zero give, and does your code need a special case for it?

## Traps

- **Stopping at the end of the list.** Ask: "What comes after the last position?" Let them run `wrap-forward`.
- **Ignoring the sign of the key.** Ask: "Which side of the position does a negative key mean?" Let them run `rising-back`.
- **Starting the first run one place off for a negative key.** Ask: "Which numbers come just before position 0?" Let them run `example-3`.
- **Writing the new entries into the old list.** A later run then adds up entries that have already changed. Ask what position 3 reads after position 0 is overwritten. Let them run `example-1`.

## Prerequisites

- Adding up part of a list.
- The remainder operator, to come back to the first position after the last.
