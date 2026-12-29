## Pattern

Add up by cell instead of by submatrix, then a greedy choice: sort the cells by how many submatrices hold them, and spend the decrements from the largest count down.

## Key insight

One unit off a cell lowers the grand total by the number of submatrices that hold the cell. Its value only says how many units it has to give. So the cells with the largest counts give up their units first.

## Questions that lead there

1. Show `question`. How many submatrices does this matrix have? Which of them change when one cell drops by one?
2. How would you find the answer with no cleverness? How many submatrices would a 500 by 500 matrix have?
3. Show `by-cell` at its start. Take the row 3, 1, 4. How many of the six lines hold the middle cell? How many hold an end cell? Now step through it.
4. You have one decrement for that row. Which cell gets it, and does the 4 being larger matter?
5. A submatrix must hold one chosen cell. Where can its top-left corner be? Where can its bottom-right corner be?
6. If there are some places to start and some to end, how many submatrices is that? Show `corners`, then step through it. Before each step, ask for the two numbers.
7. After you take a unit off a cell, does any count change? So what does the next unit off the same cell save?
8. In what order would you visit the cells, and how much would you take from each? Show `spend`, then step through it.
9. A friend took a unit from a cell with a smaller count while a larger one still had units. How would you improve their plan?

## Traps

- **Spending on the largest values.** Ask: "How many submatrices get smaller when that cell drops by one?" Let them run `wide-row-trap`: they get 19, not 18.
- **Taking more than a cell has.** A cell can't go below 0, so stop at its value and move on. Let them run `rising-row`: they get 76, not 82.
- **Counting along the row only.** The rows above and below give choices too. Let them run `tall-column`: they get 10, not 50.
- **Taking the remainder of a count before sorting.** In a large matrix the middle counts pass `10^9 + 7`, and their remainders come out small. Let them run `full-grid`: the total comes out wrong.

## Prerequisites

- Walking a matrix row by row.
- Multiplying two independent choices to count pairs.
- Sorting a list by one of its fields.
- What "modulo" means, and why a total can be reduced as you go.
