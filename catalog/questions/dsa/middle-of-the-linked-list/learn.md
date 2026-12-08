## Pattern

Two walkers move along the same list at different speeds, so that when the faster one reaches the end the slower one is at a known place.

## Key insight

If one pointer moves twice as fast, then when it reaches the end the other has covered half the list. The only thing left to decide is which middle node the slower one stops on for an even count.

## Questions that lead there

1. How would you find the middle if you knew how many nodes there are?
2. Can you find that position without counting?
3. If one pointer moves two nodes for each node the other moves, where is the slow one when the fast one ends?
4. What does the loop check, and what happens for an even count?
5. Which of the two middle nodes does the question want?

## Traps

- **Stopping on the first middle node.** Ask which node the question wants for an even count. Let them run `first-middle-trap`.
- **Rounding the half-count up.** Ask how many steps reach the middle of five nodes. Let them run `ceil-trap`.
- **Forgetting the single node.** Check what the fast pointer does on a list of one. Let them run `one-node`.

## Prerequisites

- Walking a linked list node by node, and following next links.
- Using a loop with two variables that move at different rates.
