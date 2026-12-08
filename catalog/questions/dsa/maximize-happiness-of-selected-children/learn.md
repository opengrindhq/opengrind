## Pattern

Picks happen over time, and each pick costs everyone left behind a little. Work out what each pick is worth at the moment it is made, then decide the order.

## Key insight

Every child waiting for the same number of turns loses the same points. So a larger value is always better earlier: moving it forward can only add to the total.

## Questions that lead there

1. If you pick the happiest child first, what happens to the rest?
2. A child picked on turn 3 has waited three turns. What is it worth?
3. Can a child's happiness go below zero? What should happen to it then?
4. Take two children. Which should go first, and what does swapping them change?
5. If you know the order, what is the total? Could you skip the simulation?

## Traps

- **Going below zero.** Ask what a child at 0 is worth. Let them run `no-floor-trap`.
- **Forgetting the wait.** Ask whether the children left behind lose anything. Let them run `ignore-decrement-trap`.
- **Sorting the wrong way round.** Ask which children should be picked while they are still worth the most. Let them run `increasing-six`.

## Prerequisites

- Sorting and reading a sorted list from either end.
- Simple exchange arguments: swapping two choices and comparing the totals.
