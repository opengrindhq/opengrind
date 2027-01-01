## Pattern

Put the data in the order the process uses it, then replace the process with one pass.

## Key insight

Each row gives up its values from largest to smallest. So once every row is sorted, each round is one column, read from the right.

## Questions that lead there

1. Show `question`. Which values leave in round 1, and what does that round score?
2. How would you get the answer with no cleverness at all? Show `rounds`, then step through it.
3. How many cells does each round look through, and how many rounds are there?
4. Stay on the last step of `rounds`. Read across any row of the second grid. What do you notice about the order?
5. Does the place of a value inside its row ever matter?
6. So how could you arrange each row before round 1, to make every later search free?
7. Where are all the values of round 1 now? And of round 2? Show `columns`, then step through it.
8. What happens when a row holds the same value twice?

## Traps

- **Adding each row's largest value once.** Ask: "What is left in the grid after round 1, and does it score?" Let them run `big-one-in-a-row`.
- **Taking column maxima without putting the rows in order.** Ask which round each of those values leaves in. Let them run `example-1`.
- **Adding every value taken out.** Ask how many values count toward one round's score. Let them run `all-equal-column`.
- **Sorting numbers as text in JavaScript.** Plain `sort()` puts 10 before 9. Let them run `random-grid`.

## Prerequisites

- Walking a grid by rows and by columns.
- Sorting a list, and what it costs.
