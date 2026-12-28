## Pattern

A running minimum and maximum on shifted values: split the condition into one part for each end, then walk once and keep the best earlier part for each direction.

## Key insight

Every step to the right asks a climb for one more, from every start alike. So the order of the starts never changes, and the one with the smallest value minus index is best for every later entry. Drops mirror this with the largest value plus index.

## Questions that lead there

1. Show `question`. What makes a block qualify, and what does adding an entry do to that?
2. How would you find a block with no cleverness at all? Show `every-block`, then step through it.
3. How many blocks is that for a million entries?
4. Show `two-ends` up to the two extremes. What do the entries outside them do for the gap, and for the length? Then show the cut block.
5. So which pairs of entries are worth looking at?
6. Fix a start for a climb. How high must an entry be one step away, and how high two steps away? Show `one-line`, the first start only.
7. Add a second start. Can its row ever drop below the first one? Show the second start.
8. Which one number says which start is lower, wherever we are? Show both rows carried back.
9. What changes for a drop?
10. So what do we keep as we walk? Show `one-walk`, then step through it.
11. Show `a-drop`. Which box finds the answer this time?

## Traps

- **Accepting a gap equal to the length.** Ask: "Two entries, 1 and 3. Is their gap larger than their count?" Let them run `exact-gap-trap`.
- **Counting steps instead of entries.** A block has one more entry than steps. Ask how many entries sit in a block of neighbours. Let them run `min-size-no`.
- **Keeping the largest value and forgetting the index.** Ask: "Eight equal entries, then a zero. Which of the eight should the block start from?" Let them run `late-drop`.
- **Looking only for climbs.** Ask: "What if the largest entry comes first?" Let them run `steps-down`.
- **Comparing neighbours only.** Ask: "Can small steps add up?" Let them run `climb-over-four`.

## Prerequisites

- Walking a list while keeping the smallest and largest value seen.
- Moving terms across an inequality, so each side depends on one index.
