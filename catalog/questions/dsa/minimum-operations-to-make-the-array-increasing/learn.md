## Pattern

One pass from left to right, fixing each element as cheaply as possible and carrying the fixed value forward.

## Key insight

Elements can only go up, and each one has to beat the one before it. Raising an element as little as possible keeps the bar for the next element as low as possible, so the local choice never hurts the total.

## Questions that lead there

1. Can an element ever go down? What does that mean for the choices you have?
2. Take 2, 2. How many steps does the second one need?
3. After you raise an element, what value does the next element have to beat?
4. Is it ever worth raising an element higher than it needs to be?
5. Which comparison makes two equal neighbours count as out of order?

## Traps

- **Comparing with the original neighbour.** Ask what the next element has to beat after a raise. Let them run `trap-flat-run`.
- **Allowing equal neighbours.** Ask whether an equal pair is strictly increasing. Let them run `trap-equal-pair`.
- **Counting the new value instead of the steps.** The cost is the difference, not the target. Let them run `ceiling-pair` and check the count by hand.

## Prerequisites

- A single loop that carries a value from one step to the next.
- Why a locally cheapest choice can be the best overall.
