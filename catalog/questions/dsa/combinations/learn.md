## Pattern

Backtracking in increasing order: build a choice one number at a time, then undo the last number to try the next.

## Key insight

If each new number must be bigger than the last one, every choice is built in exactly one order. So nothing repeats, and there is nothing to remove afterwards.

## Questions that lead there

1. Show `question`. Are 1, 2, 3 and 3, 2, 1 two answers or one?
2. How could you be sure to miss no choice, with no cleverness at all? Show `every-subset`, then step through it.
3. In that picture, how many rows were built only to be dropped?
4. If you add numbers one at a time, what rule on the next number stops the same choice from being built twice?
5. You are choosing 3 numbers from 1 to 4. Can the first one be 3? What is the biggest it can be?
6. Say you still need some numbers. How do you work out the biggest value the next one can have?
7. Show `in-order`, then step through it. Before each step, ask which numbers the brace will cover.
8. A choice is full. What do you save, and what do you undo before going on?
9. What if the next number could start at the one just added? Show `repeated-number`, then step through it.
10. How many boxes can sit above one full choice? What does that say about the time?

## Traps

- **Using a number twice.** Ask: "After you add a 2, where does the next number start?" Let them run `repeats-trap`.
- **Starting from the wrong place.** Moving on by one from the old start, not from the number just added, also lets numbers repeat. Let them run `largest-used`.
- **Missing the last number.** Ask: "Can a choice hold n itself?" Let them run `three-all`.
- **Saving the live list.** Ask: "You take the last number back out. What happens to the choice you saved?" Let them run `three-pick-one`.

## Prerequisites

- Recursion with a choice at each step, undone before the next choice.
- Copying a list, so that later changes don't reach the copy.
