## Pattern

Scan the neighbouring pairs of a string, and build one new string for each pair that fits.

## Key insight

Every move is one neighbouring pair of pluses, so checking each pair once finds them all. Each new row is a fresh copy of the original with only that pair changed.

## Questions that lead there

1. Show `question`. What does one move change, and what stays the same?
2. Look at the last two rows to return. Which sign do their moves share?
3. In a row of 6 signs, how many neighbouring pairs are there? And in a row of `n` signs?
4. How do you tell whether one pair is a move?
5. Show `scan` at its start. Which of the five grid rows do you expect to fill? Then step through it.
6. At the last step, the row above has already changed sign 4. Why can this pair still be a move?
7. Which three pieces do you join to build a new row?
8. At which position does the last pair start? What if the row has only one sign?
9. If every sign is a plus, how many signs do you write in total?

## Traps

- **Stopping at the first move.** Ask how many moves three pluses offer. Let them run `three-pluses`.
- **Flipping the signs in the original row.** The next pair then sees a minus that should be a plus. Let them run `three-pluses`: the second row goes missing.
- **Ending the loop one pair early.** Ask which pair the loop checks last. Let them run `pair-at-end`.
- **Jumping past both signs after a move.** Moves can share a sign. Let them run `run-of-six`: two of the five rows go missing.

## Prerequisites

- Reading a string by position.
- Taking a slice of a string and joining strings.
