## Pattern

A hash map from each value to its index, kept up to date as the array changes.

## Key insight

Replacing a value doesn't move its slot. The new value sits at the index the old one had, so one lookup and one update keep every index right.

## Questions that lead there

1. Show `question`. After the first operation, what does the array look like?
2. How would you carry out one operation with no cleverness at all? Show `scan`, then step through it.
3. In that grid, how many cells were the replacement itself, and how many were only searching?
4. With 100,000 values and 100,000 operations, how many checks could that be?
5. What would you have to know about the old value to skip the search?
6. Show `positions` at its start. How long does it take to fill this map?
7. When 8 becomes 2, which entries of the map are now out of date?
8. Step through `positions`. The third operation replaces 2, which wasn't in the array at the start. How does the map know where it is?
9. Could you record old → new for every operation and look each value up once at the end? Show `one-lookup`, then step through it.

## Traps

- **Looking each value up once in a record of old → new.** Ask: "What if a later operation changes that new value again?" Let them run `chain-back-round`.
- **Following that record until it runs out.** Ask: "Was this entry written before or after the value got here?" Let them run `example-4`, where the first slot comes out as 7 and not 8.
- **Not recording the new value.** Ask: "The next operation replaces the value you just wrote. Where will you look for it?" Let them run `one-slot-long-chain`.
- **Searching the array every time.** Ask: "What if the value is always in the last slot?" Let them run `one-slot-chain`, which is too slow that way.

## Prerequisites

- Reading and writing an array by index.
- Looking up, adding and removing a key in a map, and what each costs.
