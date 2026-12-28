## Pattern

Dynamic programming along a line: one box for each point, filled from boxes further back.

## Key insight

The most money by a point is one number, however it was made. A ride that ends here adds its pay to the number at its pickup point.

## Questions that lead there

1. Show `question`. What does each ride pay, and which rides can go together?
2. Would you take the ride that pays most first? Show `richest`, then step through it.
3. How many sets of rides are there to try, if there are 30 rides?
4. The taxi is at the last point. What could be the last thing it did? Show `last-ride` up to the first ride.
5. If that ride was the last one, what do we need to know about everything before it? Does it matter which rides those were?
6. What other ways are there to finish? Now show the other two rows.
7. So what one number should we write down for each point?
8. A ride goes from 2 to 5. Which box does its pay go on top of, and which box does the total go in?
9. What goes in the box when nobody gets off? Show `walk`, then step through it.
10. At point 6, a ride ends but the box doesn't change. Why?
11. How do you find the rides that end at a point without looking through all of them?

## Traps

- **Taking the ride that pays most first.** Ask what one long ride does to the short ones it covers. Let them run `greedy-trap`.
- **Adding the pay to the drop-off box.** Ask who was in the car while that money was made. Let them run `example-1`.
- **Leaving a box empty when nobody gets off.** Ask what the taxi has after driving a stretch with no passenger. Let them run `spaced-out`.
- **Handling the rides in the order given.** Ask whether the pickup box is final when a ride reads it. Let them run `example-2`.
- **Treating rides that meet at a point as overlapping.** Ask what the statement says about dropping off and picking up at one point. Let them run `one-per-point`.
- **Keeping the total in 32 bits.** Ask how large 30,000 big tips can add up to. Let them run `big-chain`.

## Prerequisites

- Lists of lists, to group rides by where they end.
- Filling a list from left to right, each value from earlier ones.
