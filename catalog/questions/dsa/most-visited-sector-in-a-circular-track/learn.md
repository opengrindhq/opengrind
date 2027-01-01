## Pattern

Simulation first, then a shortcut: whole laps cancel out, so only the unfinished part of a repeating walk matters.

## Key insight

Write the visits one lap to a row. Every row begins at the first checkpoint, and every full row gives each sector one visit. So the last row, from the first checkpoint forward to the last one, holds the busiest sectors.

## Questions that lead there

1. Show `question`. The runner goes from 2 to 5. Which sectors get a visit?
2. At 5, one leg ends and the next begins. How many visits is that?
3. How would you find the answer with no shortcut? Show `walk`, then step through it.
4. Stop when the first row is full. What does a full row do to the ranking of the sectors?
5. Where does the second row begin? Will a third row begin there too, and why?
6. Where does the last row stop? So which sectors have the extra visit?
7. Did we need the checkpoint in the middle? Show `no-wrap`, then step through it.
8. Now the race starts at 5 and ends at 2. Which sectors does the last row cover? Show `wrap`, then step through it.
9. In which order must the two parts go into the answer, and how does the loop get that right?
10. What does the rule return when the last row is full too? Try `every-sector-ties`.

## Traps

- **Forgetting that the last row can pass the highest sector.** Taking the smaller checkpoint up to the larger one looks right on the second example. Let them run `trap-wrap-small`, and ask which sectors the runner stands on.
- **Counting a shared checkpoint twice.** In the step-by-step walk, adding a visit at the start of every leg makes the middle checkpoints look busy. Let them run `example-2`.
- **Going from the highest sector to sector 0.** Ask what the remainder by the number of sectors gives when the runner steps onto the highest one. Let them run `example-1`.
- **Adding the two parts in the runner's order.** The list then starts with the high sectors. Let them run `example-4`.

## Prerequisites

- Loops over a range of numbers.
- The remainder operator, for stepping from the last sector back to the first.
