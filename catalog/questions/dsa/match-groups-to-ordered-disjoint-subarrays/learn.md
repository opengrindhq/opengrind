## Pattern

A greedy scan: take the first match for each group, then continue just past it.

## Key insight

A group's first match ends before any later match of it does. So it leaves the most room for the groups that follow, and nothing is lost by taking it.

## Questions that lead there

1. Show `question`. Where can the first group go? Where may the next group begin after that?
2. A group may match in several places. How would you find the answer with no cleverness at all? Show `placements`, then step through it.
3. What does each node of the tree need to know about the groups already placed? Only where the next one may begin.
4. When `[4]` moves from index 0 to index 2, which places does the next group lose? Does it gain any?
5. So if the first match of a group fails, can a later match of it work?
6. What does that let you do with every group? Show `walk`, then step through it.
7. When a start fails, why can it be crossed out for good, even for the groups still to come?
8. Each index is tried as a start at most once. What does the whole scan cost?

## Traps

- **Moving on by one index after a match.** The next piece may then reuse values. Let them run `overlap-trap`, with the picture of the slip beside it.
- **Searching from index 0 for every group.** The pieces can then be out of order. Let them run `order-trap`.
- **Jumping ahead after a partial match.** A match can begin inside the values that agreed. Let them run `self-overlap-trap`.
- **Checking only a group's first value.** Every value must agree. Let them run `first-value-trap`.
- **Leaving a gap between pieces.** Pieces may touch. Let them run `repeat-groups`.

## Prerequisites

- Arrays, and nested loops over them.
- Comparing two lists value by value.
- Recursion, for the first approach only.
