## Pattern

Build the answer for a small bag first, then reuse those answers for bigger bags. Each item type can be taken any number of times.

## Key insight

The best value for a bag of size `c` is the best of two things: nothing added, or one copy of an item that fits plus the best value for the room that copy leaves. Copies are unlimited, so that leftover room may hold the same item again. Because every smaller bag is already solved, one look back covers every case.

## Questions that lead there

1. What is the best value for a bag that holds one unit of weight? Two units?
2. For a bag of size 7, which item would you add last? What does the rest of the bag look like?
3. Can the item you add last be one you already used? What does that do to the room left?
4. If you knew the answer for every smaller bag, how would you get the answer for this one?
5. Which answers do you need to store, and in what order should you compute them?

## Traps

- **Using each item once.** Ask: "Can the bag hold two copies of the same item?" Let them run `reuse-needed`.
- **Greedy by value per weight.** Ask: "What fills the room left over after the best item?" Let them run `ratio-greedy-trap`.
- **Greedy by highest value.** Ask: "Does the most valuable item always fill the bag best?" Let them run `value-greedy-trap`.
- **Nothing fits.** Ask: "What should the answer be when no item fits?" Let them run `nothing-fits`.

## Prerequisites

- Arrays and nested loops.
- Seeing a problem as smaller copies of itself.
- Why a greedy choice can fail, at least informally.
