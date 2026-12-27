## Search over box and player positions together

The box can't move by itself. To push it left, the player must stand on its right. The box and the walls decide whether the player can get there.

It is tempting to forget the player and search over box cells only. Such a search allows a push whenever the cell ahead of the box and the cell behind it are open. The picture below runs it on the fourth example.

<figure data-figure="box-alone"></figure>

It answers 1, but the player can never stand behind the box to make that push. **What you can do next depends on two things: where the box is and where the player is.** So search over the pair. One box cell with one player cell is called a state.

From a state, the player takes one step in one of two ways:

- **A walk,** onto open floor. Only the player's cell changes, and it costs nothing.
- **A push,** into the box. The cell on the far side of the box must be open floor. The box slides there, the player takes the box's old cell, and it costs one push.

Think of one copy of the floor for each cell the box can be on. A walk stays in its copy. A push jumps to another copy. The picture below runs the search on the first example. Watch the number stay 0 while the player walks, however far that is.

<figure data-figure="free-walks"></figure>

The search keeps two lists. States reached by walking join the current list, because they have the same number of pushes. States reached by a push wait in the next list. When the current list is finished, the count goes up by one and the next list takes its place.

This is called 0-1 BFS, a breadth-first search where a step costs 0 or 1. It is often written with one double-ended queue, where free steps join at the front and paid steps at the back. The two lists do the same job.

### The box may have to go away first

In the fourth example the target is right beside the box, but the player is on the wrong side. Each step in the picture below finishes one push count.

<figure data-figure="push-away"></figure>

Look at the first copy at the end. It holds both 0s and 2s. The box came back to the cell it started on, but the player was now on the other side. A search that never lets the box return to a cell gives up here and returns -1. The answer is 3.

### Why it's correct

A list is finished only when no walk adds anything new to it. So every state that needs `k` pushes is done before any state that needs `k + 1`. The first time the box is on the target, no smaller count could have put it there. If both lists run out, every state in reach was tried, and the answer is -1.

The order must follow pushes, not steps. A plain queue takes walks and pushes in the same order, so it finds the route with the fewest steps. That route may push more, even if only its pushes are reported. Test `fewer-steps-more-pushes` catches this: that search returns 4, but the answer is 2.

### Cost

There are `m × n` box cells and `m × n` player cells, so at most `(m × n)²` states. Each is worked on once and looks at four neighbours. That is O((m × n)²) time and space. A 20 by 20 floor has at most 160,000 states.
