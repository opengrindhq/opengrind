## Pattern

Backtracking: try a choice, follow it through, and take it back when it leads nowhere. Pick the choice with the fewest options first.

## Key insight

A blank can hold only the digits missing from its row, its column and its box together. Try them one at a time, and go back when a later blank has none left. A blank with one digit left needs no guess, so fill the blank with the fewest options first.

## Questions that lead there

1. Show `question`. For one blank, which digits are ruled out, and by what?
2. Show `one-blank` with only the blank. What does its row rule out? Then its column? Then its box? Show each group after the learner answers.
3. If two digits fit a blank, can you tell from that blank alone which is right?
4. Suppose you write the first digit that fits and move on. What could go wrong later? Show `reading-order`, then step to the blank where nothing fits.
5. Which earlier blank should you go back to, and what has to be undone on the way? Step on through the picture.
6. Why does this never miss the answer?
7. On that board, was there a blank that needed no guess at the start? What would you fill first? Show `fewest-first`, then step through it.
8. What do you do when the lowest count is 2? What does a count of 0 tell you?
9. How can you count the digits that fit without reading the row, column and box each time?

## Traps

- **Forgetting the box.** A digit can be missing from its row and column and still clash in its box. Show the blank whose box rules out the 7, then let them run `example-4`.
- **Never going back.** Keeping the first digit that fits can leave a later blank with nothing. Let them run `dead-end-trap`.
- **Not clearing the blank.** A failed digit left on the board still blocks its row, column and box. Ask what the next check would see. `example-4` has a dead end two blanks after the wrong choice.
- **Clearing only some of the bit sets.** A digit taken back must leave its row's set, its column's and its box's.

## Prerequisites

- Recursion, and what has to be undone on the way back up.
- Using the bits of a number as a small set.
