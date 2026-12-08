## Pattern

Sort the ranges by where they start, then scan once and keep track of how far the ranges reach.

## Key insight

After sorting by start, an interval can only be covered by one that starts no later. So it is covered exactly when its end does not pass the furthest end seen so far. For intervals that share a start, the longer one must come first, or a shorter one would look uncovered.

## Questions that lead there

1. For two intervals, what must be true for one to cover the other?
2. If you sort by start, which intervals can cover the current one?
3. Once you know the furthest end so far, do you need any other interval to decide?
4. What goes wrong when two intervals start at the same place? Which order fixes it?
5. Does an interval that is covered ever help cover a later one?

## Traps

- **Comparing only with the previous interval.** Ask: "What if a long interval comes early and two short ones follow it?" Let them run `far-covering-trap`.
- **Treating an equal end as new.** Ask: "An interval ends exactly where a longer earlier one ends. Is it covered?" Let them run `shared-end-tail`.
- **Shorter interval first when starts match.** Ask: "Which of two intervals with the same start can cover the other?" Let them run `same-start-trap`.

## Prerequisites

- Sorting a list of pairs with a custom key.
- Keeping a running maximum while walking a list once.
