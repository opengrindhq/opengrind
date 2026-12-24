## Pattern

Interval dynamic programming with one extra number: solve every stretch of the row, for each count of boxes joined in front of it.

## Key insight

The front block either goes now, or waits for a later box of its colour while everything between is cleared. A stretch is worth more when boxes that waited are joined in front of it, so that count is part of the question.

## Questions that lead there

1. Show `question`. Which is worth more: two blocks of 2, or one block of 4? What stops the four 4s from touching?
2. How would you find the best score with no cleverness at all? Show `every-order`, then step through it.
3. In that tree, which row of two boxes is worth more than the others, and why?
4. How many different rows can be left over from 100 boxes of different colours? Could we save an answer for each?
5. Look only at the front block. What are its two choices? Show `wait-or-go`, stage by stage, and stop before the last.
6. If it waits, what has to be cleared first? Can those boxes join anything outside?
7. Are the last two boxes worth the same in both rows? Now show the last stage. What else must we know about a stretch?
8. So which three numbers name one question, and what are the choices in it? Show `stretches`, then step through it.
9. How many such questions are there, and how many choices does each try?

## Traps

- **Removing the longest block first.** Ask what a single box between two blocks of one colour does. Let them run `pocket-long`.
- **Removing the block at the left end first.** Ask what the box at the right end loses. Let them run `left-pocket`.
- **Saving answers by start and end only.** Ask whether the last boxes always score the same. Let them run `pocket-long`.
- **Handing the joined count to the boxes between.** They are cleared while the front block still waits, so nothing is in front of them. Let them run `zigzag-threes`.
- **Handing the joined count to the rest after the front block goes.** Those boxes are gone. Let them run `peak-inside`.

## Prerequisites

- Recursion that saves its answers.
- Solving a stretch of a row from shorter stretches.
- Counting work as the number of saved answers times the choices in each.
