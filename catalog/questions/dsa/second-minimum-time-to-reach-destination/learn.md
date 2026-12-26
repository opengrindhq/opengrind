## Pattern

Breadth-first search that keeps two different road counts for each place, then a short walk through the lights that turns a count into minutes.

## Key insight

All the lights change together, so the time depends only on how many roads you cross. The second smallest time is the time of the second smallest road count.

## Questions that lead there

1. Show `question`. Two walks cross the same number of roads, but different ones. Can they arrive at different minutes?
2. Can a walk with one more road ever arrive earlier? So what can we count instead of minutes?
3. How would you find every road count that reaches the end, with no cleverness? Show `every-place`, then step through it.
4. In a row of 10,000 intersections, how many rows would that fill, and how much work is each?
5. Suppose a walk reaches a place at its third smallest count. Could it still give the second smallest count at the end?
6. So what is enough to keep for each place? Show `two-counts`, then step through it.
7. Pause where two arrivals reach intersection 4 with the same count. Is the later one a second count?
8. Intersection 4 got its second count one road above its fewest. Which roads made that possible? When would it be two above?
9. You have the count. How do you tell from the minute whether the light is red? Show `lights`, then step through it.

## Traps

- **Counting a tie as the second count.** Ask whether the second smallest time may equal the smallest. Let them run `diamond-tie`.
- **Assuming the second count is always two more.** Ask what a loop of three roads does to the count. Let them run `odd-cycle`.
- **Leaving on a red light.** Ask what minute it is when they reach the third intersection, and what colour the light is. Let them run `row-of-six`.
- **Waiting at the last intersection.** The time is the minute you arrive there, whatever its light shows. Let them run `limits-short`.

## Prerequisites

- Breadth-first search and its queue.
- Whole-number division and remainders, for the light's phases.
