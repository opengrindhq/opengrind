## Pattern

Sort the stones, then read both answers off the distances between neighbours.

## Key insight

One move leaves two neighbouring stones where they are. It can end the game only if those two are one or two apart. For the most moves, every move uses up at least one free spot, and a stone that steps in by one uses up exactly one.

## Questions that lead there

1. Show `question`. Which stones may you lift now, and where may they land?
2. After a move, can a stone ever land outside the outer stones again?
3. You want the game to last. Where do you put the stone you lift?
4. Show `long-game`, then step through it. How many spots does each move cross out?
5. Can any other game be longer than this one? Why not?
6. So how can you get the most moves without playing?
7. Now for the fewest. How far apart are the outer stones when the game is over?
8. Show `first-moves`, then step through it. Which first move ends the game, and what was special about the two stones that stayed?
9. One move leaves two neighbours in place. How close must they be? Show `close-pair`, one line at a time.
10. What if both pairs of neighbours are three or more apart? Show `two-hops`, then step through it.
11. Which start needs no move at all?

## Traps

- **Counting one move only when two stones touch.** Ask: "Can the third stone land between the other two?" Let them run `edge-one-gap-two`.
- **Counting one move when two stones are three apart.** Ask: "How many spots must be filled between them?" Let them run `edge-diff-three-low`.
- **Answering zero as soon as two stones touch.** Ask: "Where is the third stone?" Let them run `edge-touching-far`.
- **Counting one free spot too many.** Ask: "Of the spots from the low stone to the high one, how many hold a stone?" Let them run `edge-tight-pair`.
- **Forgetting to sort.** Ask: "Which of the three inputs is the middle stone?" Let them run `edge-consecutive-unsorted`.

## Prerequisites

- Sorting three numbers.
- Counting the whole numbers between two others.
