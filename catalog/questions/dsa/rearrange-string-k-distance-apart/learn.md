## Pattern

Greedy placement with a cooldown: always take the most crowded letter that is allowed right now.

## Key insight

The letter with the most copies left is the one most at risk of running out of room, so it goes first. A letter just placed sits out for k - 1 places. If the greedy gets stuck, no arrangement can exist.

## Questions that lead there

1. Which letter is hardest to fit in, and why?
2. After you place a letter, which positions can the same letter not take?
3. How many letters must go in between two copies of the same letter?
4. What do you do with a letter when its cooldown ends, if it has copies left?

## Traps

- **Only keeping neighbours apart.** Ask what k means for a letter two places later. Let them run `trap-tight-letters`.
- **Rounding the slot count down.** Ask how many places the most common letter can take when the length does not divide evenly. Let them run `trap-ceiling-slots`.

## Prerequisites

- Counting letters and choosing the largest count.
- Keeping a queue of recent choices, and why a fixed gap is a sliding constraint.
