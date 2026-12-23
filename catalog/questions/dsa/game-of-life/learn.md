## Pattern

Simulate one step where every cell changes at the same moment. Every count reads the old states, and the next states are kept apart until all counts are done.

## Key insight

A cell changed early spoils the counts of its neighbours. So the old states must last until the final count. A copy of the board keeps them. So does the board itself: a cell needs only one bit, and its number has room for a second one that holds the next state.

## Questions that lead there

1. Show `question`. Which rule applies to the centre? And to the cell on its right?
2. What if you write each cell's next state as soon as you have counted it? Show `change-at-once` and step through it until the centre dies.
3. Step once more. How many live neighbours does this cell count? How many did it have in the board as given?
4. So what must every count read? What is the simplest way to keep that?
5. Show `from-copy` and step through it. Which grid is only read, and which is only written?
6. The copy costs a second grid. A cell is 0 or 1, but it sits in a whole integer. What else could that number hold?
7. If the next state goes in the second bit, how does a count read only the old state? What does a 2 count as, and a 3?
8. Show `both-states` and step through it. On the last cell, why do the two 2s beside it count as dead?
9. What is still wrong with the board after this pass? Show `drop-old`. Why couldn't the shift happen in the first pass?

## Traps

- **Changing cells as they are counted.** Ask: "Does the centre still hold the value it was given?" Let them run `example-4`.
- **Killing a live cell with three live neighbours.** Ask what the rule says for exactly three. Let them run `three-neighbours-trap`.
- **Bringing a dead cell alive with four or more.** Ask how many live neighbours the rule asks for. Let them run `crowded-dead-trap`.
- **Counting the whole number, not its first bit.** Ask what a 3 adds to the count. Let them run `example-4`.
- **Forgetting the final shift.** Ask which numbers the board holds after the first pass. Let them run `example-1`.

## Prerequisites

- Walking a grid with two nested loops, and never reading past the edge.
- Bits of a number: `& 1` reads the lowest one, adding 2 to a 0 or a 1 sets the second, `>>= 1` drops the lowest.
