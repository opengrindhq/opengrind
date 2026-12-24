## Pattern

Backtracking that counts: fill one row at a time, and let each row hand back how many boards came from it. Undo each choice before the next one.

## Key insight

Every row holds exactly one queen. So the answer for a row is the sum, over its safe squares, of the answers from the row below. A dead end is worth 0 and a full board is worth 1. A queen blocks one column and two diagonals, and each of those lines has a number that a set can hold.

## Questions that lead there

1. Show `question`. Which squares does one queen attack? How many queens can one row hold?
2. So what must you choose for each row? How many boards is that for nine queens, if you try them all?
3. When could you have known that a board was hopeless?
4. Suppose some queens are already placed. What single number do you want back from the rows below?
5. What is that number when every row has a queen? And when a row has no safe square?
6. Show `count-up`, then step through it to the first dead end. What does the 0 save us from building?
7. Step on to the first full board. Where does its 1 go?
8. Step to the end. How does the top row get its answer?
9. How many queens above must you compare with to check one square? Could you look it up instead?
10. Show `line-numbers`. What stays the same along a rising diagonal? And a falling one?
11. Every board has a mirror image. Could you count half and double? Show `half-doubled`, then step through it. What happened to the middle column?

## Traps

- **Doubling half the boards.** Ask: "When the first queen is in the middle column, where does the mirror image start?" Let them run `odd-board-trap`.
- **Checking only the column.** Ask: "Can two queens on the same diagonal attack each other?" Let them run `two-board`.
- **Forgetting to undo.** Ask what the three sets hold after a queen is taken back. A number left behind blocks squares for a queen that is gone. Let them run `four-board`.
- **Checking only the row above.** Ask whether a queen two rows up can share a column with the new one. Let them run `example-1`.

## Prerequisites

- Recursion, and using the value a call returns.
- Sets, or lists of true and false, used as a quick lookup.
