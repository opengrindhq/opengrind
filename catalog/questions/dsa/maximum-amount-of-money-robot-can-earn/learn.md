## Pattern

Dynamic programming on a grid, with one more thing in the state: how many tools are used so far.

## Key insight

Two routes into the same cell can be compared only when they have used the same number of tools. So each cell keeps three totals, the best with 0, 1 and 2 tools used.

## Questions that lead there

1. Show `question`. What does the tinted route end with, and what would it end with if the robot had no tools?
2. If you already knew the whole route, which two robbers would you stop?
3. How would you find the answer with no cleverness at all? Show `every-route`, then step through it. How fast does the number of routes grow?
4. Routes meet in the same cell. What could you keep there, so you don't walk the rest again for each one? Show `one-total`, then step through it.
5. Which robbers did that rule stop? What did it throw away in the second cell of the top row?
6. One route arrives with 5 coins and no tools left, another with 4 coins and one tool left. Which is better? What does it depend on?
7. When can you say for sure that one route into a cell beats another?
8. So how many totals does each cell need? Show `by-count`, then step through it.
9. At a robber, where can the total with 1 tool used come from?
10. Which of the three totals in the last cell is the answer?

## Traps

- **Keeping one total for each cell.** Ask what the larger total gave up to get there. Let them run `example-4`.
- **Stopping the first two robbers on the route.** Ask whether a later robber could take more. Let them run `example-3`.
- **Allowing only one tool.** Ask how many robbers the robot can stop. Let them run `two-robbers-row`.
- **Forgetting that the start can hold a robber.** Ask what the robot has after its very first cell. Let them run `lone-robber`.
- **Starting the answer at 0.** Ask whether the robot can finish below zero. Let them run `example-3`.

## Prerequisites

- Two-dimensional arrays and nested loops.
- The best path sum in a grid, with moves right and down only.
- A function that calls itself, for the first approach.
