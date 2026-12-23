## Pattern

Simulation: follow a path that bounces between two ends, and collect what it passes in one list per row.

## Key insight

The zigzag never needs to be stored. The current row and a direction give the next row, and the direction changes only at the top and bottom rows. Each letter joins its row's list as it is met, so every list is already in reading order.

## Questions that lead there

1. Show `question`. Which letters share a row, and in what order does the answer read them?
2. Which row does each letter land in, from left to right? After how many letters do the rows repeat?
3. How could you work out a letter's row from its position alone? Show `row-from-position`, then step through it. Stop before D and ask for its row.
4. Now that you know every row, how do you build the answer with no cleverness? Show `scan-rows`, then step through it.
5. How many checks is that for 1,000 letters and 1,000 rows? How many of them keep a letter?
6. What if each row had a list of its own? How often would you need to read the text?
7. You are in some row. What else must you remember to know where the next letter goes?
8. When does that change? Show `bounce`, then step through it. Before C and E, ask where the walk goes next.
9. Why is each list already in the right order?
10. What does the walk do when there is only one row?

## Traps

- **One row.** The top row and the bottom row are the same, so there is nowhere to move. Ask what the walk does, and what the period is. Let them run `single-row-trap`.
- **Turning at the wrong row.** Ask which rows change the direction, and whether two letters in a row can share a row. Let them run `three-rows`.
- **More rows than letters.** Some lists stay empty. Ask whether the walk ever turns. Let them run `more-rows-than-letters`.

## Prerequisites

- Reading a string from left to right, and building one from pieces.
- A list of lists.
- The remainder of a division, for the first approach.
