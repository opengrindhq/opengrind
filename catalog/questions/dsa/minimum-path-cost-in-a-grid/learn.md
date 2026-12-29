## Pattern

Dynamic programming on a grid, one row at a time. Each cell's least total is built from the totals of the row above and the price of the step between them.

## Key insight

What a walk pays after a cell depends only on that cell, never on how the walk got there. So each cell needs one number, the least total to reach it. That is the cheapest way in from the row above, price included, plus the cell's own value.

## Questions that lead there

1. Show `question`. Which two things does a walk pay for? Which line and which column of `move_cost` hold the price of the first step?
2. Would you start on the smallest top cell and always take the step that adds least? Show `greedy`, then step through it. What did the first choice not know?
3. If no single step is safe to pick, what do you have to try?
4. Show `every-walk`, then step through it. What does the number after the arrow mean? Which cells are worked out in both trees, and do their answers change?
5. With 50 rows and 50 columns, how does the number of walks grow with each row?
6. Does the cost of finishing from a cell depend on how you reached it? So what one number would you keep for each cell?
7. Show `totals` at its start. Why is the first row just a copy? Step twice. Which two ways lead into the 0, and where does each price come from?
8. Why can we forget the larger of the two? Step through the rest.
9. Once a row of totals is done, which earlier rows do you still need?
10. Where is the answer, and why there?

## Traps

- **Always taking the step that adds least.** Ask: "What will the steps after that cell cost?" Let them run `greedy-trap`.
- **Using the column you leave as the line of the price table.** Ask: "Which number names the line, the cell's place or its value?" Let them run `three-columns`.
- **Using the value of the cell you land on.** Ask: "Are you paying to leave this cell or to arrive at it?" Let them run `corner-start`.
- **Starting only from the smallest top cell.** Ask: "Could a larger top cell have a cheaper way down?" Let them run `two-by-two-costly`.
- **Writing the new row over the totals it still reads.** Ask: "When you fill the second cell, which row does the first total belong to?" Let them run `three-by-three-b`.
- **Forgetting the value of the cell landed on.** Ask: "Which two things does a walk pay for?" Let them run `two-by-two-min`.

## Prerequisites

- Two-dimensional lists, and using a value from one as an index into another.
- Recursion, and why working out the same answer twice is wasteful.
- Building one row of values from another.
