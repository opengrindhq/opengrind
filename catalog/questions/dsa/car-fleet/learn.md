## Pattern

Sort by position, then walk from the front and keep one value, the latest arrival so far. An item starts a new group only when it beats that value.

## Key insight

A car can't arrive before any car in front of it. So only the latest arrival in front matters: a car that would arrive later starts a fleet, and any other car joins the fleet that arrives then.

## Questions that lead there

1. Show `question`. Which car can nothing ever slow down?
2. How long does a car take if the road is empty?
3. Show `held-up` up to where they meet. When does the faster car really arrive? Now show the held-up car.
4. Which cars could hold this one up, and what must be true of their arrival times?
5. How would you count the fleets with no cleverness at all? Show `every-car-ahead`, then step through it.
6. Which car blocks each car that joins? Why is it the same one every time?
7. So what is the one number to keep, and in what order must we take the cars?
8. Show `walk`, then step through it. At each car, ask first: above the line, or not?
9. What happens to a car whose time is exactly on the line?
10. How can you compare two times exactly, using only integers?

## Traps

- **Comparing speeds.** Ask: "The car behind is faster. Does it have enough road left to catch up?" Let them run `speed-trap`.
- **Comparing with the car just ahead, by its time alone.** Ask when that car really arrives. Let them run `nearest-raw-trap`.
- **Counting a tie as a new fleet.** Ask what the statement says about catching a fleet at the target. Let them run `all-merge-at-target`.
- **Multiplying in 32 bits.** Ask how big the products can get. Let them run `value-limits-pair`.

## Prerequisites

- Sorting items by a key.
- Time is distance divided by speed.
- Comparing two fractions by cross-multiplying.
