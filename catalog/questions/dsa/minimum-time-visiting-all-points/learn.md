## Pattern

A sum over neighbouring pairs, where each pair's cost is read from its two gaps.

## Key insight

One diagonal second closes a unit of both gaps. So the smaller gap closes on the way, and a leg takes as many seconds as its larger gap.

## Questions that lead there

1. Show `question`. Can you work out one leg, from a point to the next, without looking at the others?
2. Show `one-leg` at its start. How many units are there to close in x, and how many in y?
3. What does one diagonal second do to the two gaps? Step through the first two seconds.
4. Which row fills first? What does the walk do after that? Step to the end.
5. There were 7 units to close. Why did the walk take only 4 seconds?
6. Could any walk do this leg in 3 seconds? Which gap stops it?
7. So what is the time of a leg, read straight from its two points?
8. Show `every-leg`, and predict the seconds before each step. What happens when the two gaps are equal?
9. Why can we add the legs up?

## Traps

- **Adding the gaps.** Ask: "How many seconds does one diagonal step take?" Let them run `manhattan-trap`.
- **Measuring from start to end.** Ask: "Where is the walk after the second point?" Let them run `back-and-forth`.
- **Dropping the absolute value.** Ask: "The next point is to the left. What is the gap?" Let them run `falling-points`.

## Prerequisites

- Absolute values and differences of coordinates.
- Walking a list in neighbouring pairs.
