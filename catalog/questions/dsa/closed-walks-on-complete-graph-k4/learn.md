## Pattern

Dynamic programming over steps. Count how many walks stand at each vertex, and work out the next step's counts from this step's.

## Key insight

What a walk can do next depends only on where it stands. And X, Y and Z are alike: swap two of their names and the graph is unchanged. So two counts are enough, the walks at O and the walks at any one other vertex.

## Questions that lead there

1. Show `question`. From O, where can one step go? Can a walk of one step end at O?
2. How would you count the walks of four steps with no cleverness at all? Show `every-walk`, then step through it.
3. How many walks would that try for 20 steps? What do the orange boxes have in common?
4. Two walks both stand at Y with the same number of steps left. Does it matter how they got there?
5. Show `one-more-step` up to the walks sorted by vertex. What happens to row X if you swap the names X and Y? So which counts are always equal?
6. Which of these walks can step to O? Show the next group. How does that sum use only one count?
7. Which can step to X? Why does the walk's own vertex get a dot? Show the last group.
8. Show `step-by-step`, then step through it. Why do both sums read only the row above?
9. Why is no walk counted twice in the blue sum?
10. Is the answer just a quarter of all the walks, rounded down? Guess first, then show `a-quarter` and step through it.

## Traps

- **Changing the count at O too early.** Ask: "When you work out the count at X, is the count at O still the old one?" Let them run `example-1`.
- **Counting in 32 bits.** Ask: "How big is the count at O after 22 steps?" Let them run `twenty-two-steps`.
- **Leaving out the remainder.** Ask: "How big are the counts after 50 steps?" Let them run `fifty-steps`.
- **Rounding a quarter down.** Ask: "After an even number of steps, does O have more walks than X, or fewer?" Let them run `eight-steps`.

## Prerequisites

- A loop that updates two variables at once.
- What a remainder is, and that you can take it after each sum.
- Recursion that tries every choice.
