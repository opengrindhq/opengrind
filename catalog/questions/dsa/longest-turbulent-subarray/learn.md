## Pattern

Walk the array once, and remember just enough about the run ending at each position to extend it.

## Key insight

For a valid run, only the direction of the last step matters. A rise can only be followed by a fall, and a fall by a rise. So the best run ending here depends on the best run ending at the previous position with the opposite direction.

## Questions that lead there

1. Between two neighbours, does the array rise, fall, or stay the same?
2. For a run to be turbulent, what must the next step be after a rise?
3. Can a run pass over two equal neighbours?
4. How many numbers do you need to know about the run ending at position i to extend it at i + 1?
5. Which of the two numbers grows when the next step is a rise?
6. What should the lengths be when a run has just started?

## Traps

- **Counting any change.** Ask: "Does a steady climb count as turbulent?" Let them run `trap-steady-climb`.
- **Carrying a run across a tie.** Ask: "What happens to a run when two neighbours are equal?" Let them run `trap-tie-breaks`.
- **Starting every run at zero.** Ask: "How long is a run of a single element?" Let them run `single-zero`.

## Prerequisites

- Comparing neighbours in an array.
- Running totals updated in one pass.
