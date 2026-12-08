## Pattern

A shortest-path search that keeps more than one answer per place, then a simulation that turns a count into a time.

## Key insight

The lights only care how many roads you have crossed. So the time is a function of the road count alone, and the job is to find the second road count that reaches the destination.

## Questions that lead there

1. Does the time depend on which roads you took, or only on how many?
2. What is the fewest roads that reach the last intersection?
3. Can a route reach it one road longer, or does it always take two more?
4. If two routes tie at the same count, is that a new count?
5. Once you know the count, how do you turn it into minutes?

## Traps

- **Counting a tie as a second answer.** Let them run `diamond-tie`.
- **Assuming the next count is two roads longer.** Ask them what an odd loop of roads does to the count. Let them run `odd-cycle`.
- **Forgetting the red light at each intersection.** Ask what happens if they arrive at a red light and leave at once. Let them run `row-of-six`.

## Prerequisites

- Breadth-first search and its queue.
- Integer division and remainders for the light cycle.
