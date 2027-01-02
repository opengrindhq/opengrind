## Pattern

Count with two hash sets. Keep the touched rows and the touched columns, and never build the matrix.

## Key insight

A cell is empty only if its row and its column are both untouched. So the count is the untouched rows times the untouched columns.

## Questions that lead there

1. Show `question`. After the first task, how many cells are still blank, and how did you count them?
2. Could we store the whole matrix when `n` is 100,000?
3. What is enough to remember about the tasks done so far?
4. Pick one untouched row. How many empty cells does it have? What about a touched row?
5. Show `every-row`, then step through it. Which numbers appear in the column of counts?
6. What is a quicker way to add the same number many times?
7. Show `pushed-together`, then step through it. What decides the height of the block, and what decides its width?
8. In the last task, row 1 comes up again. What changes, and what stays the same?
9. So what must the code check before it counts a row as touched?
10. What would go wrong without that check? Show `repeated-task`, then step through it.

## Traps

- **Counting tasks instead of different rows and columns.** Ask what a repeated task changes. Let them run `same-line-repeated`, then show the picture of the repeated task.
- **Subtracting a full row and a full column.** Ask which cell lies on both. Let them run `single-cross`, where this gives 3 and the answer is 4.
- **Multiplying in 32 bits.** In C++ or Java, two 32-bit counts overflow. Let them run `corner-overflow`.
- **Visiting every row after each task.** It gives the right counts but runs out of time on `distinct-diagonal`.

## Prerequisites

- Hash sets: adding a value, and reading how many different values they hold.
- The number of cells in a block is its height times its width.
