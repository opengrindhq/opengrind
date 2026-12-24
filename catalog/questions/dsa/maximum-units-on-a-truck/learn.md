## Pattern

Fill a limited number of places with the best items first, when every item takes one place. Rank by what one item gives, not by how many there are.

## Key insight

Every box takes one place on the truck, so only the units in one box matter. Loading the fullest boxes first can't be beaten: any swap brings in a box with the same units or fewer.

## Questions that lead there

1. Show `question`. How much of the truck does one box use up? Does that depend on its type?
2. If the truck had one place, which box would you load?
3. And for the second place, what would you ask?
4. Show `pick-best` at its start. Which cells would you load first? Now step through it.
5. In the last round there are more boxes than free places. What do you do?
6. Look at the table of rounds. What work is repeated? How many looks is that for 1,000 types?
7. Do the units in a box ever change? What could you do once, before you start loading?
8. Show `sorted-load`, then step through it. Why does the walk never have to go back up?
9. The truck is full. Can you swap a box on it for one left behind and gain?
10. Show `most-boxes`, then step through it. Which boxes were left behind, and why do they matter?

## Traps

- **Most boxes first.** Ask: "What does one box of that type bring?" Let them run `most-boxes-trap`.
- **Input order.** Ask what the order of the input says about the units. Let them run `input-order-trap`.
- **Sorting the wrong way.** Lowest units first loads the worst boxes. Let them run `example-1`.
- **Loading a whole type that doesn't fit.** Ask how many places are free before it goes in. Let them run `many-boxes-small-room`.
- **Expecting the truck to fill up.** Ask what ends the loop when every box is loaded and places are left. Let them run `example-3`.

## Prerequisites

- Sorting with a custom key.
- Taking the smaller of two numbers to stay inside a limit.
- Keeping a running total and stopping at a limit.
