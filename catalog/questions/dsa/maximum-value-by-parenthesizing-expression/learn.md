## Pattern

Interval dynamic programming. Solve every stretch of the expression, shortest first. Build each longer stretch from two shorter ones and the operator between them that runs last.

## Key insight

Any grouping has one operator that runs last, and its two sides are worked out apart. A minus is largest when its right side is smallest, and two negative sides multiply to a positive. So keep the smallest value of every stretch as well as the largest.

## Questions that lead there

1. Show `question`. What do the parentheses change, and what do they leave alone?
2. How many groupings do four digits have? What happens to that count at 15 digits?
3. We don't know which operator runs first. What can we say about the one that runs last?
4. Show `last-minus` up to the two sides. Does the grouping on one side change the other?
5. Step on to the right side's two values. Which one do you want to take away, and why? Then step to the end.
6. So what must we remember about every stretch?
7. Show `which-ends` with only its headings. For plus, which values give the largest result? For minus? Step through them.
8. Why does times need all four products?
9. How many stretches does an expression with `n` digits have? Which can you solve first?
10. Show `both-extremes`, then step through it. Before each step, ask which cells will be read.
11. What if a minus always took away the largest value? Show `wrong-end`, then step through it. Which value was never used?

## Traps

- **Taking away the largest value.** Ask: "When you subtract a group, which of its values leaves the most?" Let them run `min-of-right-trap`.
- **Keeping only the largest value of each stretch.** Ask: "Where would the -20 come from?" Let them run `example-4`.
- **Multiplying only smallest by smallest and largest by largest.** Ask: "What if one side is below zero and the other above?" On 3-4-1-8*1-1-4 it gives 40, but the answer is 47.
- **Starting the best and worst at zero.** A stretch may never reach 0. Ask: "What is the smallest value of 4 - 2?" Let them run `example-2`.
- **Filling the table row by row from the top.** Ask what the top right cell reads. The cells below it must be there first. Let them run `mixed-typical`.
- **Working from left to right.** Ask: "Must the first operator run first?" Let them run `zero-gap`.
- **Returning the last best value found, not the cell for the whole expression.** Ask: "What if there is no operator to try?" Let them run `single-digit`.

## Prerequisites

- Two-dimensional arrays and nested loops.
- Multiplying and subtracting negative numbers.
- Filling a table from small cases to large ones.
