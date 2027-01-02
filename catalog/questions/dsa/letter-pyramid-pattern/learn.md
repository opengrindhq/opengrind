## Pattern

Simulation: build the rows one at a time, each from its own row number.

## Key insight

Each row down gains a letter and a space, two characters, so each side loses one space. The bottom row has none at its sides. So row `i` needs one space per side for each row below it, which is `n - i`.

## Questions that lead there

1. Show `question`. Which letters does row `i` hold, and how many characters do they take with the spaces between them?
2. How wide is every row? Which row fills that width with no spaces at its sides?
3. Suppose you don't know how many spaces a row needs. How could you still get its letters into the middle? Let them answer, then show `widen` and step through it.
4. How many rounds did each row take? What does that number match?
5. What does each row gain over the row above it? So what happens to the spaces on each side?
6. So how many spaces go on each side of row `i`? Let them answer, then show `rows-below` and step through it.
7. Add up the two sides and the middle of row `i`. Does the total depend on `i`?
8. What if we take the number of letters away from the width, and halve the rest? Which row goes wrong first? Let them work it out, then show `counts-letters`.
9. How many characters are written in all? Can any method write fewer?

## Traps

- **Counting letters, not characters.** Three letters take five characters. The first two rows still come out right, so `example-1` passes. Let them run `rows-5` and look at row 3.
- **Forgetting the spaces on the right.** The row looks the same on a screen, but the string is too short. Let them run `example-1`.
- **Leaving a space after the last letter.** That makes a row one character too wide. Let them run `rows-1`, where the answer is a single letter.
- **Stopping one row early.** The loop must include the bottom row. Let them run `rows-1`, which would return an empty list.

## Prerequisites

- A loop that counts from 1 up to `n`.
- Getting the letter that is `k` places after `A`.
- Joining strings and making a string of a given number of spaces.
