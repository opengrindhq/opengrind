## Pattern

Greedy: always take from the two piles with the most stones left. Then find the score directly from two limits.

## Key insight

Every turn uses two stones, and at least one comes from outside the biggest pile. Each fact limits the score. The answer is the smaller limit, because it can always be reached.

## Questions that lead there

1. Show `question`. What does one turn need, and when does the game end?
2. With three piles of 5, what happens if you use only the first two piles until they are empty?
3. Which two piles should you take from, so that no pile is left alone with many stones?
4. Show `turn-by-turn`, then step through it. Before each step, ask which two piles go next.
5. How many stones did seven turns use, and why was one left?
6. Could you know the score without playing? Show `rest-runs-out` at its start.
7. Each turn uses two stones. What does that say about the most turns? Take one step.
8. How many stones of the biggest pile can one turn take? Where does the other stone come from? Take one step.
9. Which limit is the answer, and how do you reach it? Take the last step.
10. What changes when the piles are equal? Show `half-the-stones`, then step through it.
11. In the last step, why can't the two stones in a column come from the same pile?

## Traps

- **Halving the total and stopping there.** Ask: "Can one turn take two stones from the big pile?" Let them run `one-dominant-pile`.
- **Adding the two smaller piles and stopping there.** Ask how many stones that many turns would use. Let them run `example-2`.
- **Choosing two piles once and keeping them until one is empty.** Ask what is left in the third pile. Let them run `example-2`.
- **Subtracting the smallest pile instead of the biggest.** Ask which pile can have stones nobody can use. Let them run `one-dominant-pile`.
- **Rounding an odd total up.** Ask what the last stone would go with. Let them run `example-3`.

## Prerequisites

- Finding the largest of three numbers and their sum.
- Whole-number division, rounded down.
