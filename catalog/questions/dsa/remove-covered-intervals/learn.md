## Pattern

Sort the intervals by where they start, then scan once and keep the furthest end seen so far.

## Key insight

In order of start, every interval already read starts early enough to cover the next one. Only the ends are left to compare, and the furthest end speaks for all of them. When two starts are equal, the longer interval goes first.

## Questions that lead there

1. Show `question`. What two things must be true for one interval to cover another?
2. How would you count the ones that stay with no cleverness at all? Show `every-pair`, then step through it.
3. Which rows of the grid cost the most, and why?
4. Suppose we read the intervals in order of start. Show `one-number` up to the next bar. Which half of the rule is already settled?
5. Three intervals have been read. Which one fact about them decides whether the next is covered? Now show the furthest end.
6. Can an interval that comes later cover one we have already counted?
7. What if two intervals start at the same place? Which should be read first?
8. Show `walk`, then step through it. Before each step, ask: does this bar go past the red line?
9. A dropped interval might have covered others. Why can we forget it?

## Traps

- **Comparing only with the interval just before.** Ask: "What if a long interval comes early and two short ones follow it?" Let them run `far-covering-trap`.
- **Reading the shorter interval first when starts match.** Ask: "Which of the two can cover the other?" Let them run `same-start-trap`, then show the picture of the shorter bar read first.
- **Counting an interval that ends exactly at the furthest end.** Ask: "Does it stick out of the longer one?" Let them run `shared-end-tail`.
- **Scanning in the order given.** Ask: "Could an interval that comes later in the list cover this one?" Let them run `unsorted-cover`.

## Prerequisites

- Sorting a list of pairs by one value, then by another when the first is equal.
- Keeping the largest value seen while walking a list once.
