## Pattern

Two pointers from the two ends of each row, moving towards the middle, with a change applied to each value as it moves.

## Key insight

Reversing a row only makes mirror cells trade places, and inverting doesn't care where a value stands. So each trade can do both changes, and each cell is handled once. The middle cell of an odd row trades with nobody, but it must still be inverted.

## Questions that lead there

1. Show `question`. What are the two changes, and what happens to the top row at each one?
2. How would you write that in the plainest way? Show `two-copies`, then step through it.
3. How many times is each value written?
4. Follow the blue and orange cells. Where does the first value of a row go, and which value takes its place?
5. Does it matter whether a value is inverted before or after it moves?
6. So what could you do to two cells in a single step? Show `trade-ends` and step to the first trade.
7. The two ends were different, and the row looks the same after the trade. Were both changes really made?
8. Where do left and right stand after one trade in a row of three cells? What does that cell still need?
9. When should the loop stop? Step through the rest of `trade-ends`. Then show `middle-missed`: what did that loop leave undone?

## Traps

- **Skipping the middle cell.** The loop stops when left and right meet. Ask: "What should a one by one grid holding 0 return?" Let them run `one-cell-zero`.
- **Forgetting the flip.** Every value is inverted but none moves. Ask: "Which value is at the left after the row is reversed?" Let them run `lopsided-row`.
- **Trading without inverting both.** Only one of the two values is changed on the way. Ask: "Which of these two cells has had both changes?" Let them run `all-zeros-two`.

## Prerequisites

- Looping over a grid, row by row.
- Swapping two values in a list.
- Using 1 minus a value to turn 0 into 1 and 1 into 0.
