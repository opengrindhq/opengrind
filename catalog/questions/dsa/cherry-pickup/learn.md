## Pattern

Two routes that move in step through a grid, sharing the same cells where they cross.

## Key insight

Walking the way back backwards turns the round trip into two walkers that both go from the top-left to the bottom-right. Because they move together, their positions after each move can be stored as a pair of rows. A cell both walkers stand on at once is only one cell.

## Questions that lead there

1. Write out the round trip in your own words. Which cells does it visit twice, and which cherries can it pick twice?
2. Suppose you pick the best trip out first. What can that do to the trip back?
3. Walk the return trip backwards. What kind of route is it now?
4. After 3 moves, where can each walker be? Is one row number enough to say where a walker is?
5. What is the most cherries the two walkers can have by the time both are at the bottom-right corner? How do you build that from earlier moves?
6. What happens when both walkers are on one cherry?

## Traps

- **Taking the best trip out first.** Ask: "What does that trip leave for the way back?" Let them run `greedy-trap`.
- **Counting a shared cell twice.** Ask: "When both walkers stand on the same cherry, how many do they pick?" Let them run `shared-cherry-trap`.
- **Counting the start cell twice.** On a one-cell grid both walkers stand on that cell from the start. Ask how many cherries the trip picks. Let them run `single-cherry`.

## Prerequisites

- Grid dynamic programming with right and down moves.
- Keeping a table over the state of several things at once.
