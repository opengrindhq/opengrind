## Pattern

Backtracking: make one choice, go deeper, then undo it and try the next. Drop a branch as soon as it can't work.

## Key insight

Once two queens attack each other, no later queen can fix the board. So check each queen as it is placed, against every queen above it. A queen blocks one column and two diagonals, and each of those lines has a number that a set can hold.

## Questions that lead there

1. Show `question`. Which squares does one queen attack? How many queens can one row hold?
2. So what must you choose for each row? How would you find every board with no cleverness at all?
3. Show `full-boards`, then step through it. When two early queens clash, what does the last queen change?
4. How many boards is that for nine queens?
5. When could you have known that a board was wrong?
6. Show `row-by-row`, then step through it to the first dead end. What does a row with every square crossed out tell you?
7. Where does the search go from there, and what must it undo?
8. Step on to the first full board. Why doesn't the search stop there?
9. How many queens above must you compare with to check one square? Could you look it up instead?
10. Show `line-numbers`. What stays the same as you go down a falling diagonal? And a rising one?
11. What if each queen were checked only against the row just above? Show `row-above-only`, then step through it.

## Traps

- **Returning the first board.** Ask how many boards four queens have. Let them run `four-queens`.
- **Checking only the row above.** Ask whether a queen two rows up can share a column with the new one. Let them run `seven-queens`.
- **Forgetting to undo.** Ask what the three sets hold after a queen is taken back. A number left behind makes boards go missing. Let them run `eight-queens`.
- **One set for both diagonals.** Ask whether queens at row 0, column 2 and row 3, column 1 attack each other. They don't, but `0 + 2` and `3 - 1` are both 2, so one shared set says they do. Let them run `four-queens`.

## Prerequisites

- Recursion, and how a call returns to the one that made it.
- Sets, or lists of true and false, used as a quick lookup.
