## Search from each land cell

You can't judge a land cell by its four neighbours. It may have land beside it and still be shut in with that land. Or that land may be the start of a long path to the edge.

So follow the land. Take each land cell in turn, and search the land joined to it by a side. If the search meets the edge of the grid, the cell can walk off. If it runs out of land first, the cell can't, so count it.

The picture below runs this on the last example. Rows and columns count from zero. Watch the three joined cells in columns 1 and 2.

<figure data-figure="each-cell"></figure>

Those three cells must share one answer, because any of them can walk to the others. Yet each starts a search of its own and walks the same land again.

That repeated work is what makes this slow. A 500 by 500 grid can have sea all round its edge and land everywhere inside. That is about 248,000 land cells, and each search walks all of them. With `m` rows and `n` columns the time is O((mn)²). The space is O(mn), for the cells one search has seen and its queue.

## Flood from the edge once

Every walk that leaves the grid passes through land on the edge. So don't ask each cell whether it can get out. Start at the edge and walk in. All the land you reach can walk off, and all the land you miss can't.

Mark every land cell on the four edges as reached, and put it in a queue. Take the front cell off and look at its four sides. Land there that isn't reached yet can step to this cell and leave the way it does. Mark it as reached, and put it at the back of the queue. When the queue is empty, count the land that was never reached.

Spreading out from a start like this is called a flood fill. Using a queue makes it a breadth-first search. Here the search has many starts, one for each land cell on the edge.

The picture below runs the flood on the same grid. Watch which land is still not reached when the queue is empty.

<figure data-figure="flood"></figure>

### Why it is correct

If a land cell can walk off, there is a path of land from it to the edge. Follow that path backwards. Its edge cell is reached at the start, and the flood then reaches each next cell along it. So the flood misses no cell that can walk off.

It also reaches nothing else. It only ever steps from a reached cell to land beside it, and that land can walk back the same way.

Two near-misses are worth running:

- **Counting all the land away from the edge.** In test `trap-interior-linked`, the middle cell is not on the edge, but the land to its left is. It can walk off, so the answer is 0, not 1.
- **Stepping diagonally.** In test `trap-diagonal`, the middle cell touches the corner land only at a corner. No walk goes that way, so the answer is 1. The picture below shows the mistake.

<figure data-figure="corner-step"></figure>

### Cost

A cell is marked as reached when it joins the queue, so it joins at most once. Each cell taken off checks four sides. One pass over the grid finds the starts, and one more counts what is left. The time is O(mn). The space is O(mn), for the reached marks and the queue.
