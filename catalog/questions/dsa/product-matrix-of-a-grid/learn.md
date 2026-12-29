## Pattern

Read the grid as one line. Split each answer into the values before the cell and the values after it, and build both kinds of product with one walk from each end.

## Key insight

A cell's answer is the product of everything before it times the product of everything after it. Each of those grows from its neighbour's by one multiplication, so nothing is ever divided. That matters because 12345 is 3 × 5 × 823: a total can become 0, and no division brings the answers back.

## Questions that lead there

1. Show `question`. Which cells multiply into the top-left answer? Do rows and columns matter to that product?
2. The full product has far too many digits to store. When can you take the remainder, and why doesn't it change the result?
3. If you read the grid row by row into one line, at which position is row r, column c? How do you get back?
4. Show `every-other`, then step through it. How many multiplications is that for 100,000 cells?
5. Would one total for the whole grid do, with a division for each cell? Show `one-total`, then step through it. What happens when 823 comes in?
6. So a cell's own value must never go in. Into which two groups does leaving it out split the line?
7. How does the product of the values before one position grow into the product for the next? Show `from-front`, then step through it.
8. What would the same walk from the other end give? Show `from-back`, then step through it.
9. Which box of `prefix` and which box of `suffix` make the answer at position k? Show `join`, then step through it.

## Traps

- **Dividing one total by each cell.** Ask: "The total is 0 modulo 12345. What can you divide it by to get 2?" Let them run `modulo-zero-pair`.
- **Using the box that includes the cell.** The answer needs suffix at k + 1, not at k. Ask: "Is the cell's own value in that box?" Let them run `example-1`.
- **Turning a position back with the number of rows.** The row is k divided by m, the number of columns. Ask: "How many cells do you pass before the next row starts?" Let them run `example-4`.
- **Leaving the last product as it is.** Two remainders under 12345 can multiply to far more. Ask: "Is the product of two remainders itself a remainder?" Let them run `example-3`.
- **Taking the remainder only at the end.** In C++, Java and JavaScript the product outgrows the number type first. Ask: "How large is a billion times a billion times a billion?" Let them run `limit-trap-grid`.

## Prerequisites

- A grid as a list of rows, and a walk over a list from either end.
- The remainder of a division, and that it can be taken after each multiplication.
