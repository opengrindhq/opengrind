## Pattern

Build the answer one item at a time, keeping the cheapest result for each small summary of what has been built so far.

## Key insight

The cost of the houses so far can be summarised by the colour of the last house and the number of neighborhoods. The cheapest way to reach each summary is all you need to extend the row by one house.

## Questions that lead there

1. How many paintings are there for 100 houses in 20 colours?
2. Which facts about the houses painted so far decide what the next house can do?
3. When does the neighborhood count go up, and when does it stay the same?
4. Do you need to remember the whole row to know those facts, or less?
5. So what should a table entry hold, and how many entries are there per house?

## Traps

- **Charging painted houses.** Ask what a house that is already painted costs. Let them run `one-house-painted`.
- **Accepting fewer neighborhoods.** Ask whether the target says exactly or at most. Let them run `all-free-two`.
- **Always the cheapest colour.** Ask what happens to the count when every house takes the same colour. Let them run `greedy-trap`.

## Prerequisites

- Nested loops over a small table.
- Dynamic programming over a sequence, with one state for each prefix.
- Reading a count of blocks off a sequence (neighborhoods or runs).
