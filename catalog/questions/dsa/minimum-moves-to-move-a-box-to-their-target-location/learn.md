## Pattern

0-1 BFS over states: breadth-first search where a state is the box's cell and the player's cell, a walk costs 0 and a push costs 1.

## Key insight

Which pushes are possible depends on where the player can stand, so the box's cell alone is not enough. Search over both cells together. Finish every free walk before counting the next push, and the first time the box is on the target its count is the fewest.

## Questions that lead there

1. Show `question`. Where must the player stand to push the box onto the target, and how does the player get there?
2. What if we track only the box, and allow a push whenever the cells on both sides of it are open? Show `box-alone`, then step through it.
3. The search answered 1. Which cell did the player need, and what is in the way?
4. So what two things decide what can happen next?
5. A walk and a push each change something. What does each one change, and what does it cost?
6. Draw one copy of the floor for each box cell. Which step stays in its copy, and which leads to another? Show `free-walks`, then step through it.
7. Why must every free walk be finished before the first waiting push is taken?
8. In the fourth example the player is on the wrong side of the box. What is the only push possible? Show `push-away`, then step through it.
9. The box returns to the cell it started on. Why is that not a wasted visit?
10. How many states can a 20 by 20 floor have?

## Traps

- **Tracking only the box.** Ask how the player gets behind it. Let them run `player-cut-off`.
- **Counting walks as moves.** Ask how many pushes there are in the first example. Let them run `example-1`, where counting every step gives 3 and the answer is 1.
- **Never letting the box return to a cell.** Ask which side the player is on the second time. Let them run `example-4`, where this gives -1 and the answer is 3.
- **Walking through the box.** Ask what happens when the player steps into the box's cell. Let them run `player-behind-box-in-corridor`.
- **Pushing without checking the cell ahead.** The box ends up inside a wall. Let them run `random-quarter-walls`.
- **One plain queue for walks and pushes.** It finds the fewest steps, not the fewest pushes. Let them run `fewer-steps-more-pushes`.

## Prerequisites

- Breadth-first search on a grid, and why it finishes one distance before the next.
- Checking that a neighbour is inside the grid and not a wall.
- Marking a pair of values as visited, not just one.
