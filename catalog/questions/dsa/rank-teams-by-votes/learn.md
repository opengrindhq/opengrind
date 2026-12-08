## Pattern

Ordering items by a list of counts, compared one position at a time, with a plain tie-break at the end.

## Key insight

Each team has a row of counts, one per position. Comparing two teams means reading their rows from the first position onwards, and the first difference decides. Sorting by that row, negated, gives the whole ranking in one step.

## Questions that lead there

1. Two teams have the same first-place votes. What do you look at next?
2. How would you store the votes so that a team's record can be read in order?
3. Can you compare two teams using only their records? What does the first difference mean?
4. When the records are identical, which rule applies?
5. In what order should the sorting read the positions?

## Traps

- **Looking only at first places.** Ask: "What happens when two teams tie on first place?" Let them run `second-place-breaks`.
- **Keeping the order of the first vote for ties.** Ask what the rule says when every position is tied. Let them run `full-tie`.
- **Forgetting the direction.** Ask whether more votes should come first or later. Let them run `descending-votes`.

## Prerequisites

- Sorting with a custom key, and how tuples compare.
- Counting with a table of counts.
- Stable and unstable sorting, at least informally.
