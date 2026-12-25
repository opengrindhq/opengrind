## Pattern

Split the total by kind of garbage. Each truck costs its bags plus the drive to its last stop, and a running total of the roads gives every drive.

## Key insight

A truck can stop at the last house with its own kind, because every other bag of that kind is on the way there. It can't stop sooner. So each drive is fixed by one house number.

## Questions that lead there

1. Show `question`. Only one truck works at a time. Does the order of the trucks change the total?
2. What does picking up all the bags cost? Does it matter which truck takes each one?
3. Think about the glass truck alone. Does it have to go to the end of the street?
4. When it reaches the last house with glass, can it have missed a bag?
5. How can one walk along the houses find that house for all three kinds? Show `last-houses`, then step through it.
6. One truck stops at house 2 and another at house 3. Which roads do they both drive?
7. How can you add those roads only once? Show `drive-times`, then step through it.
8. What is left to add for each truck? Show `truck-by-truck`, then step through it.
9. What should happen for a kind no house has?

## Traps

- **Driving every truck to the end of the street.** Ask: "What does the glass truck pick up after house 0?" Let them run `trap-early-last-stop`.
- **Counting roads from the truck's first stop.** Ask where every truck starts. Let them run `trap-gap-before-first-stop`.
- **Sending a truck with nothing to pick up.** Ask what the code reads when a kind was never seen. Let them run `example-4`.

## Prerequisites

- Running totals over a list, also called prefix sums.
- Remembering the last place something was seen during one walk.
