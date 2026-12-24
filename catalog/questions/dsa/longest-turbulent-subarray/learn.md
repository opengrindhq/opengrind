## Pattern

One pass that keeps the best run ending at each position, split by whether its last step rose or fell.

## Key insight

Whether the next value can join a run depends only on the run's last step. A rise joins a run that last fell, and a fall joins a run that last rose. So two lengths are all we need to carry along.

## Questions that lead there

1. Show `question`. Which steps rise, which fall, and which do neither?
2. How would you find the longest run with no cleverness at all? Show `every-start`, then step through it.
3. Look at the last few rows of the grid. What did we check again and again?
4. A run ends at this value, and the next value is bigger. What must you know about the run to say whether it can go on?
5. So how many lengths do you need to keep at each position, and what does each one mean?
6. The next step is a rise. Which of the two lengths does it build on, and what happens to the other one? Show `two-lengths`, then step through it.
7. Two rises come in a row. Which values can still be part of a later run?
8. Two neighbours are equal. What should both lengths be now? Show `carried-over`, then step through it.

## Traps

- **Counting any change.** Ask: "Does a steady climb take turns?" Let them run `trap-steady-climb`.
- **Carrying a run across an equal pair.** Ask: "Can one run hold both of these values?" Let them run `trap-tie-breaks`.
- **Going back to 1 on a second rise.** Ask: "Do the two values of this step make a run on their own?" Let them run `example-4`.
- **Changing one length before reading it.** Ask: "Which value of the other length does this step need, the old or the new?" Let them run `example-1`.
- **Starting both lengths at 0.** Ask: "How long is a run of one value?" Let them run `two-descending`.

## Prerequisites

- Comparing neighbours in an array.
- Updating a running value in one pass.
