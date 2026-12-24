## Pattern

Count pairs by a key. Tally the items seen so far by the one value that matters, and read each new item's partner from the tallies.

## Key insight

Only the seconds left over after whole minutes matter. A song that leaves 20 needs one that leaves 40, and one that leaves 0 needs another 0. So one look at a tally of the earlier songs gives all of a song's pairs.

## Questions that lead there

1. Show `question`. Which two of these songs add up to a whole number of minutes?
2. How would you count the pairs with no cleverness at all? Show `every-pair`, then step through it.
3. How many pairs is that for 60,000 songs?
4. Look at the rows of 40 and 100 in the grid. Why are they whole in the same column?
5. So what about a song's length matters, and what doesn't?
6. A song leaves 20 seconds over. What must its partner leave?
7. And a song that leaves 0?
8. Going through the songs in order, what would you want to know about the earlier ones? Show `tally-leftovers`, then step through it.
9. At the song of 20 seconds, how did one look find two pairs?
10. Why does the song join its own tally only after the look?

## Traps

- **Pairing only songs with equal leftovers.** Ask: "Does a song leaving 20 pair with one leaving 40?" Let them run `same-leftover-trap`.
- **Looking for a leftover of 60.** Ask what a song of 120 seconds needs from its partner. Let them run `zero-leftover-trap`.
- **Tallying the song before the look.** Ask whether a song of 30 seconds would find itself. Let them run `thirty-repeats`.

## Prerequisites

- Arrays and a single pass over them.
- Division with a remainder, and what is left over.
