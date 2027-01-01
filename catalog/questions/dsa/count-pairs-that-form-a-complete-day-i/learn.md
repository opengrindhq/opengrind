## Pattern

Count pairs by a key. Tally the items seen so far by the one value that matters, and read each new item's partner from the tallies.

## Key insight

Only the hours left over after whole days matter. An entry that leaves 6 needs one that leaves 18, and one that leaves 0 needs another 0. So one look at a tally of the earlier entries gives all the pairs a new entry makes with them.

## Questions that lead there

1. Show `question`. Which two of these entries add up to a whole number of days?
2. How would you count the pairs with no cleverness at all? Show `every-pair`, then step through it.
3. How many pairs is that for 100 entries? And for 100,000?
4. Look at the rows of 30 and 6 in the grid, from the column of 18 on. Why are they whole in the same column?
5. So what about an entry matters, and what doesn't?
6. An entry leaves 6 hours over. What must its partner leave?
7. And an entry that leaves 0?
8. Going through the entries in order, what would you want to know about the earlier ones? Show `tally-leftovers`, then step through it.
9. At the entry of 18 hours, how did one look find two pairs?
10. Why does the entry join its own tally only after the look?

## Traps

- **Counting only sums of exactly 24.** Ask: "Is 48 hours a whole number of days?" Let them run `mixed-residues`.
- **Looking for a leftover of 24.** Ask what an entry of 48 hours needs from its partner. Let them run `two-whole-days`.
- **Tallying the entry before the look.** Ask whether an entry of 12 hours would find itself. Let them run `two-half-days`.
- **Using each entry in one pair only.** Ask: "Can the first 48 pair with both of the others?" Let them run `example-2`.

## Prerequisites

- Arrays and a single pass over them.
- Division with a remainder, and what is left over.
