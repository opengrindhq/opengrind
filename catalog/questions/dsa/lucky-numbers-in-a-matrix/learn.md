## Pattern

Work out one number for each row and one for each column first. Then check every cell against its two numbers.

## Key insight

Every cell in a row asks for the same smallest number, and every cell in a column asks for the same largest. So each answer is worked out once and kept. A cell is lucky when it equals both of its kept numbers.

## Questions that lead there

1. Show `question`. Why is 10 lucky, and why is 1 not?
2. How would you check one cell with no cleverness at all? Show `each-cell`, then step through it.
3. Read down the finished list. Which answers were worked out more than once?
4. What is the least you need to know about a row to settle all its cells? Would one number do?
5. Which number would you keep for a row? Show `row-numbers` and step through it.
6. Which number would you keep for a column, and why isn't it the smallest again? Show `column-numbers` and step through it.
7. With those numbers kept, how much does one cell have to read? Show `match` and step through it.
8. Look at 1, 12 and 10 in that picture. Which of their two tests does each one pass?
9. Can a grid have two lucky numbers? What would each one say about the other's row?

## Traps

- **Checking only the row.** Ask: "Is the smallest number in a row always the largest in its column?" Let them run `row-minimums-trap`.
- **Checking only the column.** Ask: "Could a smaller number sit in the same row?" Let them run `column-maximums-trap`.
- **Swapping the number of rows and columns.** Ask what happens when the grid isn't square. Let them run `wide-lucky-inside`.
- **Starting a row's smallest at zero.** Ask which number in the grid could ever be below it. Let them run `example-1`.

## Prerequisites

- Walking a grid with two nested loops, by row and column number from 0.
- Finding the smallest or largest number of a list in one pass.
