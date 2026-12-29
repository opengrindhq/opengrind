## Pattern

Replace a chase with a race: compare everyone's fewest moves to one square, the target.

## Key insight

A ghost that needs as many moves to the target as you, or fewer, can be there waiting. A ghost that needs more can't stop you anywhere on your way. So only the move counts matter.

## Questions that lead there

1. Show `question`. What is the simplest plan a ghost could follow to stop you?
2. So what would you want to know about each ghost, and about yourself?
3. How could one search measure everyone's moves to the target? Show `rings`, then step through it.
4. You and a ghost are on the same ring. Do you escape?
5. The target can be 20,000 moves away. How many squares would the rings visit?
6. What does one move do to the x gap and the y gap? So how many moves does a ghost need, with no search? Show `two-gaps`, then step through it.
7. Could a ghost that needs more moves than you still catch you on the way? Show `met-on-the-way` up to your way to the ghost. How many moves do you each have left from there?
8. So what does that say about the ghost's whole trip? Now show what you both have left.

## Traps

- **Letting a tie pass.** Ask: "You both arrive on the same turn. Are you safe?" Let them run `ghost-on-start-tie`.
- **Measuring in a straight line.** Ask how many turns it takes to go three across and three up. Let them run `slanted-ghost`.
- **Measuring from the ghost to you.** Ask where the ghost has to be to stop you. Let them run `ghost-behind`.
- **Checking only ghosts that stand on your way.** Ask what a ghost off to the side can do while you walk. Let them run `tie-off-axis`.

## Prerequisites

- Points on a grid, and absolute value.
- A single pass over a list.
- Breadth-first search helps for the first approach, but the final one doesn't need it.
