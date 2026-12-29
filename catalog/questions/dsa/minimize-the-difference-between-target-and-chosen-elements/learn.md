## Pattern

Dynamic programming over the totals that can be made, one row of the grid at a time.

## Key insight

After some rows, only the total matters, not which numbers made it. Many choices share a total, and there are at most 4,901 totals, so one mark for each total covers every choice.

## Questions that lead there

1. Show `question`. With only one row, how would you find the answer?
2. With several rows, how would you do it with no cleverness at all? Show `every-choice`, then step through it.
3. How many choices is that for 70 rows of 70 numbers?
4. Two boxes at the bottom are orange. What do they share? If there were a third row, could they ever end differently?
5. So what do we need to remember after each row? How large can a total get?
6. We have the totals so far, and a new row offers a 4. What happens to each total? Show `totals`, then step through it.
7. Why does each row start with an empty line?
8. In the last line, which mark gives the answer? Let them say, then step through `closest`.
9. If a line is a row of bits, what single operation moves every mark by 4?

## Traps

- **Dropping totals above the target.** Ask whether going past the target could ever be the nearest. Let them run `overshoot-wins`.
- **Taking the number nearest to what is missing, row by row.** Ask whether the rows still to come could undo a good start. Let them run `staircase`.
- **Marking the same line instead of a new one.** Ask what an old mark would mean once this row is used. Let them run `example-2`.
- **Starting with no marks at all.** Ask what the first row's numbers are added to. Let them run `one-cell`.
- **Forgetting the absolute value.** Ask what the gap is when every total is above the target. Let them run `far-above`.

## Prerequisites

- Lists and nested loops.
- A list of true and false marks, indexed by a number.
- Bit shifts and OR, for the fast version only.
