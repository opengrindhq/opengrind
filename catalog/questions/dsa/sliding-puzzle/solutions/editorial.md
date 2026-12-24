## Search arrangements level by level

A tile you slide into place may have to move out again to let another one past. So the board can't tell us which slide is best. We have to look ahead.

The simple way is to try things. Slide a tile, go on from the new board, and never return to a board already seen. Stop when the target appears. This is a depth-first search: it follows one line of slides as far as it goes. The picture below runs it on the first example.

<figure data-figure="dive"></figure>

It finds the target, but after 12 slides. Two slides are enough. The first way found is only one way, and nothing makes it the shortest.

### Take the nearest boards first

Think of every board as a point. A line joins two points when one slide turns one board into the other. Now the question is a familiar one: how many lines are on the shortest path from the start to the target?

Every slide costs exactly one step. So look at all boards one step away, then all boards two steps away, and so on. The first time we take the target, no nearer place is left for it to be.

A queue keeps that order. It is a line where boards join at the back and leave from the front. A board taken at 1 step adds boards at 2 steps, and those belong behind every board at 1.

This is breadth-first search. The picture below runs it on the same board. Watch the rows: each one is finished before the next begins.

<figure data-figure="nearest"></figure>

Eight boards are taken here. The target was found while its row was still being filled, but it waited its turn.

### Write a board as six digits

The search must know which boards it has reached. Write each board as a text of six digits, the top row then the bottom row. The start above is `103425`. A hash map from that text to its steps answers "seen before?" and "how far?" in one lookup.

Cells are now numbered 0 to 5, so list each cell's neighbours once. Cell 2 ends the top row and cell 3 starts the bottom one. They are next to each other in the text, but not on the board.

### Why some boards can't be solved

Every slide moves the empty cell to a neighbour. To leave the bottom right corner and come back, it needs an even number of slides, as on a chessboard's two colours. Each slide is also one swap. So a board with the empty cell in that corner must be an even number of swaps from the target.

The board `[[2,1,3],[4,5,0]]` has only 1 and 2 swapped. That is one swap, an odd number, so it can never be solved. The code needs no special rule for this. The search takes every board it can reach, the queue runs empty, and it returns -1.

### Traps

- **Remember the boards you reach.** Any slide can be undone. On `unreachable-swap`, a search with no memory goes round forever.
- **Record a board when it joins the queue,** not when it is taken. Otherwise it can join several times while it waits.
- **Don't treat cells 2 and 3 as neighbours.** That adds a slide the puzzle doesn't have, and `deepest` then takes 9 steps when the answer is 21.

### Cost

Six different values can be arranged in 6! = 720 ways, and any start can reach only half of them, 360. Each board joins the queue at most once and tries at most three slides. So the work has a fixed limit: O(1) time and O(1) space.

On a grid of R rows and C columns, there are (R × C)! arrangements. Copying one takes R × C steps. That is O((R × C) × (R × C)!) for both time and space, so this search only suits small boards.
