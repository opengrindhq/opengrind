## Pattern

Work out where things land by running a process on positions instead of on the values themselves, then assign the sorted values in that order.

## Key insight

The reveal routine's moves depend only on how many cards there are. Run it on the positions and you get the order the positions are revealed in. Dealing the sorted values into that order gives the answer.

## Questions that lead there

1. Take a deck of three cards and follow the routine by hand. Which card comes up first?
2. Does the routine care what the card values are, or only where they sit?
3. So what could you run instead, to find the order the places come up in?
4. How would you store that order, and how would you move the front of it to the back?
5. Once you know the order, which value goes into the first place it reveals?

## Traps

- **Returning the cards sorted.** Ask what the reveal order is for a deck of three after sorting. Let them run `three-cards`.
- **Rotating the queue the wrong way.** Ask which card goes to the bottom after the first reveal. Let them run `four-cards` and follow each move.

## Prerequisites

- Queues and removing from the front.
- Sorting a list of numbers.
