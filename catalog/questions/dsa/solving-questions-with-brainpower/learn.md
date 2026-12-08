## Pattern

Work backwards and remember the best result from each position, so each choice reads answers that are already known.

## Key insight

Once the exam reaches a position, the choices made before it no longer matter. So each position needs only one number, the best score from there on. A solve jumps past the blocked questions to a position whose best score is already known, and a skip moves to the next one.

## Questions that lead there

1. How many plans are there if you try every solve-or-skip choice?
2. If you know the best score from the question after this one, can you decide this question?
3. Which later position does solving this question lead to, and how do you find its best score?
4. What does the choice at one position change for the positions after it?
5. What should the answer be for a position past the last question?

## Traps

- **Ignoring brainpower.** Ask how many questions a solve blocks. Let them run `brainpower-trap`.
- **Comparing only with the next question.** Ask what a solve costs besides its points. Let them run `greedy-next-points-trap`.
- **Equal points.** When points repeat, the spacing of solves still decides the total. Let them run `repeat-points`.

## Prerequisites

- Arrays and simple loops that go backwards.
- Storing one answer per position so later steps can read it.
