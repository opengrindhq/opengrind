## Pattern

Interval dynamic programming. Solve every stretch of the expression, shortest first. Build each longer stretch from two shorter ones and the operator between them that runs last.

## Key insight

Any grouping has one operator that runs last, and its two sides are worked out apart. No value is below zero, so a larger side never makes a smaller result. The least and greatest value of each side are all we need to keep.

## Questions that lead there

1. Show `question`. What do the parentheses change, and what do they leave alone?
2. How many groupings do four digits have? What happens to that count at sixteen digits?
3. We don't know which operator runs first. What can we say about the one that runs last?
4. Show `last-plus` up to the two sides. Does the grouping on one side change the other?
5. Step on to the right side's two values. Which one gives the least whole, and which the greatest? Then step to the end.
6. Would a right side of 20 ever help? What does that say about what to remember for each stretch?
7. Is the same true when the last operator is a times? What if a side is 0?
8. How many stretches does an expression with `n` digits have? Which can you solve first?
9. Show `both-ends`, then step through it. Before each step, ask which cells will be read.
10. What if we only ever joined the next digit on the right? Show `left-to-right`, then step through it. Which cells stay empty?

## Traps

- **Working from left to right.** Ask: "Must every group start at the first digit?" Let them run `chain-trap`.
- **Trusting a rule: multiply first for the least, add first for the greatest.** Ask: "What does a zero do to a product?" Let them run `mixed-small`.
- **Starting the least value at zero.** Every real value is at least 0, so nothing ever replaces it. Let them run `example-1`.
- **Reading the operator after the stretch's first digit every time.** The operator sits at the split. Let them run `example-4`.
- **Filling the table row by row from the top.** Ask what the top right cell reads. The cells below it must be there first. Let them run `middle-wins`.
- **Returning the last best values found, not the cells for the whole expression.** Ask: "What if there is no operator to try?" Let them run `example-3`.
- **Using 32-bit integers.** Ask how large sixteen nines multiplied together get. In C++ or Java, let them run `value-cap`.

## Prerequisites

- Two-dimensional arrays and nested loops.
- Filling a table from small cases to large ones.
