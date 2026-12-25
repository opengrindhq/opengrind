## Pattern

Fix what is forced, then multiply the choices left in each separate gap.

## Key insight

Seats fill sections two at a time from the left, so which seats share a section is already decided. Only the gap between two sections holds a choice. A gap with `p` plants has `p + 1` places for its divider. Choices in different gaps don't affect each other, so they multiply.

## Questions that lead there

1. Show `question`. Which two seats must share the first section? Which two share the next?
2. How would you count the ways with no cleverness at all? Show `every-set`, then step through it.
3. How many sets of dividers is that for a corridor of 100,000 positions?
4. Look at the set that worked. Which two seats does its divider stand between?
5. Show `two-gaps` up to the second gap. If a gap holds one plant, how many places can the divider take? And with two plants?
6. Does moving the divider in the first gap change what the second gap can do? So how do the two counts combine? Now show every split.
7. While you read the corridor from the left, how do you know that a seat opens a new section?
8. What do you need to remember from one position to the next? Show `walk`, then step through it.
9. What if the number of seats is odd? Show `odd-seat`. And what if there are no seats?
10. What goes wrong if you multiply by the plants in a gap, not its places? Show `touching`.

## Traps

- **Multiplying by the plants.** Ask: "How many places does a divider have when the gap holds no plants?" Let them run `touching-sections`.
- **Counting gaps inside a section.** Ask: "Can a divider stand between the two seats of one section?" Let them run `gap-in-middle-trap`.
- **Forgetting the odd seat.** Ask what the last section holds when a seat is left over. Let them run `example-3`.
- **Forgetting a corridor with no seats.** Ask what the product is when no gap was ever counted. Let them run `no-seats`.

## Prerequisites

- Reading a string once while keeping counters.
- Multiplying the numbers of ways of separate choices.
- Taking a result modulo a number after each multiplication.
