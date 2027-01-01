## Pattern

Simulation with a loop inside a loop: one loop over the rows, and one over the letters of a row.

## Key insight

The row number gives both facts about a row. Row `i` starts at position `i - 1`, counting `A` as 0, and has `i` letters. So letter `k` of the row, with `k` from 0, is at position `(i - 1) + k`. There is no need to walk there from `A` or to look at the row above.

## Questions that lead there

1. Show `question`. Which letter does row 3 start on, and how many letters does it have?
2. Which letter is in both row 2 and row 3? So can one letter just keep moving forward through the whole triangle?
3. Suppose you go back to A for every row. How many letters do you skip before row 4 starts? Let them answer, then step through `walk-from-a`.
4. How many letters did we walk in all, and how many did we keep?
5. Count the letters from 0, so A is at 0. At which position does row `i` start?
6. Now take letter `k` of that row. What is its position? Let them answer, then step through `letter-by-letter`.
7. How do you turn a position into a letter in your language?
8. Show `jump-to-start`. What happened to the crossed cells?
9. What if the letter never went back between rows? Which row goes wrong first? Let them answer, then step through `keep-counting`.
10. What does the code return when `n` is 0? Does that need a special case?
11. Why does the question stop at 13 rows? Where would row 14 end?

## Traps

- **Carrying on from the row above.** Rows 1 and 2 still come out right. Ask where row 3 should start, then let them run `three-rows`.
- **Starting one letter late.** Counting from 0, row 1 starts at position 0, not 1. Let them run `example-2`, where the only row comes out as B.
- **Stopping one row early.** A loop that ends too soon loses the last row. Let them run `example-2`, where nothing comes back.
- **Returning one blank row when n is 0.** No rows means an empty list. Let them run `no-rows`.

## Prerequisites

- Loops, and a loop inside another loop.
- Building a string one character at a time.
- Turning a number into a letter, such as `chr(ord('A') + 2)` in Python, which gives C.
