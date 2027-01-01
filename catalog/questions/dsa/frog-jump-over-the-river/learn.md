## Pattern

One scan over the leaves, with a marker per position and a count of the positions still empty.

## Key insight

Only the first leaf on a position matters. So each leaf is read once, and the count of empty positions says when to stop.

## Questions that lead there

1. Show `question`. Which positions does the frog need? Which leaf in this example is no use to it?
2. Ask about position 1 alone. At which second does it get a leaf? Can it ever lose it?
3. How would you find the answer with no cleverness at all? Show `each-position`, then step through it.
4. Why is the answer the latest of those seconds, and not the earliest?
5. How many times was the leaf at second 0 read? What would that cost with 100,000 leaves and 100,000 positions?
6. Now read each leaf only once. How many positions can one leaf change?
7. What do you need to remember to know whether a leaf filled an empty position?
8. How do you know every position is filled, without checking them all again? Show `one-scan`, then step through it.
9. What should happen if the leaves run out? Let them answer, then show `no-leaf`.
10. Could we just count the different positions seen? Let them answer, then show `counts-too-much`.

## Traps

- **Counting leaves past the target.** Ask: "Which position did the 5 fill?" Let them run `outside-range-trap`.
- **Counting a repeated leaf.** Ask what a second leaf on the same position changes. Let them run `duplicates-before`.
- **Stopping when a leaf lands on the target.** The target is only one of the positions. Let them run `reverse-order`.
- **Forgetting the -1.** Ask what the code returns when the loop ends by itself. Let them run `example-2`.
- **Counting seconds from 1.** The first leaf lands at second 0. Let them run `example-3`.

## Prerequisites

- Arrays and a single pass over them.
- An array of true or false values, looked up by position.
