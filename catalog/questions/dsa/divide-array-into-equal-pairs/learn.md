## Pattern

Count how often each value appears, then judge only the counts. The positions of the elements do not matter.

## Key insight

Equal values can always be paired with each other. So a value can be fully paired only when its number of copies is even. Every value has to pass that test.

## Questions that lead there

1. Does the order of the list change whether a split exists?
2. For one value, when can all of its copies be paired off with nothing left?
3. What does that rule say about the number of copies each value may have?
4. How could you check every value in one pass, without storing a count for each?
5. What is left in your bookkeeping at the end if every value passes?

## Traps

- **Enough copies is not enough.** Ask what happens to a third copy of a value. Let them run `odd-counts-trap`.
- **Only neighbours.** Ask whether equal values must sit next to each other. Let them run `unsorted-pairs-trap`.

## Prerequisites

- Counting occurrences with a map or a set.
- Reasoning about even and odd totals.
