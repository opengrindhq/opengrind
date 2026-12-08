## Pattern

Simulation: repeat one fixed set of rules on the board until a round changes nothing.

## Key insight

Every round uses the board as it stands at the start of the round. Mark everything first, clear everything together, then let the columns fall. Only after that does the next round look for lines.

## Questions that lead there

1. Which candies are already part of a line of three before anything moves?
2. If you clear one line, what do the candies above it do?
3. Could a new line appear after they fall? How would you find out?
4. What should happen to two lines that share a candy?
5. How would you know when to stop?
6. In one round, what has to happen before the next round starts?

## Traps

- **Looking only across the rows.** Ask: "Does a line have to run side to side?" Let them run `vertical-triple`.
- **Stopping after one round.** Ask: "After the candies fall, can anything line up?" Let them run `cascade`.
- **Clearing one line at a time.** Ask: "If you clear the top row first, what is left of the column?" Let them run `l-shape`.

## Prerequisites

- Nested loops over a two-dimensional array.
- Copying an array before changing it.
- Keeping an order while moving items to one end of a list.
