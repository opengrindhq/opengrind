## Pattern

Breadth-first search over values: each value from 0 to 1000 is a place, and each move is a road to another.

## Key insight

What you can do from a value depends only on the value, not on the route to it. So try each value once, in order of steps, and the first time a move lands on the goal is the fewest.

## Questions that lead there

1. Show `question`. From 2, which values can one step reach?
2. Which of those could a second step start from? What about a landing below 0 or above 1000?
3. Can the goal itself lie outside that range? Show `range-first`, then step through it.
4. So which check comes first, the goal or the range?
5. How would you find the fewest steps with no cleverness? Show `rounds`, then step through it.
6. In round 3, we try 1 again. Can anything new come of it?
7. What should we write down so that no value is tried twice?
8. Which of the waiting values should go next, and why does a queue give that order? Show `each-once`, then step through it.
9. When a move lands on the goal, how do we know no shorter way is left?
10. How many values can ever be taken, and how many moves does each one try?
11. How do we find out that the goal can't be reached?

## Traps

- **Checking the range before the goal.** The last step may land outside. Let them run `one-step-above`, or `trap-below` for a goal below 0.
- **Going on from a value outside the range.** From 0 with 1001, two adds would give 2002, but the second is not allowed. Let them run `no-step-from-outside`.
- **Always moving toward the goal.** In `example-4`, adding 3 over and over gives 4, 7, 10, 13 and steps over 11. The XOR has to come first.
- **No record of reached values.** With an odd start and only even entries, the search never ends by itself. Let them run `parity-stuck`.

## Prerequisites

- A queue: first in, first out.
- A map or an array to remember the steps to each value.
- XOR on two integers.
