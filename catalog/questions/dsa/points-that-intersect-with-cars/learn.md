## Pattern

Write down where the coverage changes, then add the changes up in one pass along the line.

## Key insight

The number of cars overhead changes only where a car starts and just past where one ends. Two writes for each car are enough, and a running total then says how many cars are over each point.

## Questions that lead there

1. Show `question`. Which points have two cars, and which have none?
2. What goes wrong if you add up the lengths of the cars? Show `add-lengths`, then step through it.
3. How could you make sure a point is counted only once? Show `mark-points`, then step through it.
4. Which visits in that run taught us nothing? What if 100 cars each covered the whole line?
5. Walk along one car from left to right. Where does the number of cars overhead change?
6. A car ends at 5. Is point 5 covered? So at which point has the car gone?
7. Show `write-changes`, then step through it. How many boxes does a very long car touch?
8. How do you get from those changes back to the number of cars at a point?
9. Show `sweep`, then step through it. Why does point 4 add only one to the count? Why are 7 and 8 crossed out?

## Traps

- **Adding up the lengths.** Ask: "What happens to a point that two cars both cover?" Let them run `overlap-pair`.
- **Taking the car away at its end.** Ask: "A car covers only point 1. What ends up in box 1?" Let them run `single-point-car`.
- **Too few boxes.** Ask: "A car ends at 100. Where does its second change go?" Let them run `full-line`. In JavaScript the write past the end is silent, so ask for the box number instead.
- **Leaving out the end when marking points.** Ask how many points a car from 1 to 1 covers. Let them run `single-point-car`.

## Prerequisites

- Arrays and a single pass over them.
- Keeping a running total.
- A set, which holds each value once.
