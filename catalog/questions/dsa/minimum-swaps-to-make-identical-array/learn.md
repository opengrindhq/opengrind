## Pattern

Draw an arrow from where each value is to where it belongs. The arrows form separate loops (cycles), and the number of loops gives the number of swaps.

## Key insight

One swap adds at most one loop. A finished array has one loop for each position. So the fewest swaps are the number of positions less the number of loops.

## Questions that lead there

1. Show `question`. Which value is already where it should be?
2. How would you fix the array by hand, one position at a time? Show `swap-home`, then step through it.
3. Some of those swaps brought two values home. When does that happen?
4. How could you tell that no other plan uses fewer swaps?
5. Show `loops` up to the arrays. Where does the value at position 0 belong? How would you look that up fast?
6. Now show the arrows. How many arrows can lead into one box, and why?
7. So what shape must every path make? Show the loops.
8. What do the arrows look like when the arrays match? How many loops is that?
9. What can one swap do to the number of loops? Show `one-swap`, one drawing at a time.
10. So from three loops, how many swaps at least? Can you always reach that number?
11. How do you count loops in code without counting one twice? Show `walk-loops`, then step through it.
12. What do you do with a start that is already marked? Show `count-swaps`, then step through it.

## Traps

- **Counting the positions that differ and halving.** Ask: "Does every wrong value trade places with just one other?" Let them run `three-cycle`.
- **Returning the number of loops.** Ask how many loops there are when nothing needs to move. Let them run `rotated-five`.
- **Counting pairs that are out of order.** That is the count for swaps between neighbours. Ask whether the two values must be next to each other. Let them run `reversed-six`.
- **Sorting b instead of matching a.** Ask whether a has to be in order. Let them run `unsorted-five`.
- **Counting a loop again from each of its positions.** Ask what the marks are for when a new walk begins. Let them run `three-cycle`.

## Prerequisites

- Arrays, and swapping two of their values.
- A map from a value to its position.
