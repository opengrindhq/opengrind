## Pattern

Build a random arrangement one position at a time, choosing each value evenly from the ones still free.

## Key insight

An arrangement is fair only if every position gets an even choice among the values not yet placed. Walking from the end and choosing from a shrinking range gives that. Choosing from the whole range each time does not.

## Questions that lead there

1. How many orders are there for three values? What chance should each one have?
2. If you swap two random positions once, which orders can you reach from three values?
3. When you fill the last position, how many values are left to choose from?
4. So how should the range of your random pick change as you go?
5. Which array should reset return, and does a shuffle change it?

## Traps

- **One swap is enough.** Ask which orders are reachable with a single swap from three values. Let them run `fair-three`.
- **Picking from the whole range every time.** Ask how many sequences of random picks there are for three values, and whether six orders can share them evenly. Let them run `even-three`.
- **reset returning the shuffled array.** Ask what reset should return after a shuffle. Let them run `reset-after-shuffle`.

## Prerequisites

- Arrays and swapping two positions.
- Using a random number generator to pick an index in a range.
