## Pattern

Greedy filling: put each letter on the current line if it fits. One pass over the letters, keeping the count of lines and the width of the current line.

## Key insight

Letters already on the line never change, so one number, the line's width, says whether the next letter fits. A letter that doesn't fit is the first one on a new line, so that line starts at the letter's width.

## Questions that lead there

1. Show `question`. How wide is one x? How many of them can one line hold?
2. How would you check by hand whether the next letter fits? What would you add up again each time?
3. What one number would save you from adding the line up again?
4. Before any letter is written, how many lines are there, and how wide is the current one?
5. Show `fill-lines` at its start, then step through it. At the tenth letter, stop: does it fit?
6. The next letter doesn't fit. How many lines are there now, and what is already on the new one?
7. Can a finished line ever change? So what do you need to remember about it?
8. Could you add up all the widths and divide by 100? Show `total-is-not-enough`, one part at a time.
9. Show `turned-away-at-the-limit` and step through it. Which box is left empty, and why is that wrong?
10. After the last letter, where is the answer?

## Traps

- **Dividing the total.** Ask whether a letter can be cut between two lines. Let them run `total-is-not-the-answer`.
- **Refusing an exact fit.** Ask whether a line may be exactly 100 pixels wide. Let them run `exact-fill-then-break`.
- **Starting a new line at 0.** The letter that didn't fit is lost. Let them run `example-1`: the last line comes out 21 wide, not 28.
- **Counting lines from 0.** Ask how many lines a single letter uses. Let them run `one-letter`.

## Prerequisites

- Looping over a string and looking up a value by letter.
- Keeping a sum up to date in a loop.
