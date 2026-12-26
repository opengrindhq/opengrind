## Pattern

Count what each number adds to the answer, instead of simulating the whole process. Sorting then gives every count in one pass.

## Key insight

A number stops once at every different value below it, whatever the other numbers do. That count is its level. From smallest to largest, the level goes up by one when the value changes and stays the same when it repeats.

## Questions that lead there

1. Show `question`. Which number moves first, and where does it go?
2. How would you get the answer with no cleverness at all? Show `each-move`, then step through it.
3. What does the code have to do again before every move?
4. With 50,000 different values, about how many moves are there?
5. Look at the finished grid. Which values did the 9 stop at on its way down? And the 6?
6. Could a number skip a value? Could a lower value disappear before a number gets to it?
7. So what decides how many moves one number makes?
8. Two numbers are equal. How do their moves compare?
9. If you go from the smallest number to the largest, when does the level change? Show `whole-path`, then step through it.
10. Compare the two finished grids. What did the second way never have to do?

## Traps

- **One move for each number above the smallest.** Ask where the 6 goes first in `[6, 1, 4]`. Show the picture one-move-each, then let them run `three-levels`.
- **Counting every smaller number.** Ask how many moves the 2 makes in `[1, 1, 2]`. Show the picture repeats-counted, then let them run `repeat-not-a-level`.
- **Adding the level only when the value changes.** Ask whether each copy of a value makes its own moves. Let them run `many-repeats`.
- **Starting the level at 1.** Ask how many moves the smallest number makes. Let them run `two-equal`.

## Prerequisites

- Sorting an array and reading it in order.
- Keeping a running total in one pass.
