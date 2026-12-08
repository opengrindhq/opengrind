## Pattern

Repeatedly remove the largest item from a set that changes after each removal.

## Key insight

Each turn needs only the two heaviest stones, and a smash puts back at most one stone. A structure that hands back the largest item quickly means you never sort the whole pile again.

## Questions that lead there

1. Which two stones does each turn use? Does the rule ever care about the others?
2. How would you find the two heaviest stones in a pile you sort once?
3. After a smash, how much of the pile has changed?
4. What if the pile changes a lot? Would you want to sort it again every turn?
5. What should happen to the heavier stone when the two differ?
6. How many turns can there be for a pile of n stones?

## Traps

- **Smashing the two lightest stones.** Ask: "Which two stones does the rule name?" Let them run `small-pair-trap`.
- **Discarding both stones after an unequal smash.** Ask: "What is left after the two stones meet?" Let them run `unequal-pair`.

## Prerequisites

- Sorting a list and reading its ends.
- Priority queues, or a heap, and what the top element is.
