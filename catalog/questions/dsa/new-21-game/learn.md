## Pattern

Dynamic programming over the totals, from low to high, with a sliding window that keeps the sum each total needs.

## Key insight

The chance of being on a total is the sum of the chances of the totals one draw can start from, divided by `max_pts`. From one total to the next, that sum gains at most one number and loses at most one. So keep it, and never add it up again.

## Questions that lead there

1. Show `question`. On which totals does she draw again, and on which does she stop?
2. Listing every order of draws is hopeless. What smaller question could we ask about each total?
3. She starts on 0. What is the chance that she is ever on 1?
4. From which totals can one draw take her to 2? Why can we add their chances? Show `add-again`, then step through the first two totals.
5. She stops on 3. Can a draw start there? So which totals feed 4? Step on.
6. Can one draw take her from 0 to 5? Step to the end. Which boxes make the answer, and why can we add them?
7. Look at two rows of the grid. How much of the second was already added for the first?
8. What changes in the sum from one total to the next? Which total joins, and which leaves? Show `slide`, then step through it.
9. What is the highest total she can end on? What if `n` is at least that?

## Traps

- **Letting totals that end the game into the sum.** Ask: "Does she draw again from there?" Let them run `past-k-trap`, where the answer comes out above 1.
- **Never taking the oldest chance out.** Ask: "Can one draw still reach this total from 0?" Let them run `window-trap`.
- **Taking the oldest chance out one total too early.** Ask: "How far back can the largest draw start?" Let them run `typical-ten`.
- **Leaving out the early return when the answer is certain.** Ask: "Which totals can she never reach?" Let them run `max-pts-one`, where the sum loses a total that never joined.

## Prerequisites

- Probability: equally likely outcomes, and adding the chances of outcomes that can't both happen.
- Filling a list from left to right, where each value uses earlier ones.
- Keeping the sum of a moving range.
