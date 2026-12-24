## Search the resting places

Moving through a maze is easy when you can stop anywhere. This ball can't. It passes over most cells, and only some of them can hold it.

A tempting start is to forget the rolling and walk one cell at a time. If the walk reaches the destination, say yes. The picture below runs that on the second example, where the destination is marked `end`.

<figure data-figure="one-cell"></figure>

The walk stands on the destination, so it answers `true`. But the cells above and below are open, and a ball in that column rolls straight past. The answer is `false`. The walk used cells where the ball can never make a choice.

The ball only gets a choice when it has stopped. So the places worth searching are the start and the cells where a roll ends. From each one there are at most four next stops, one for each direction. That makes a graph: the stops are its nodes, and each roll links one stop to the next.

Keep a set of marked stops and a list of stops waiting to be tried. Take one off the list and roll all four ways. If a roll ends on a cell with no mark, mark it and add it to the list. This is a depth-first search, because it takes the newest stop first.

The picture below runs it on a smaller maze. Blue cells are marked, and pink cells are the ones this step's rolls pass over. Watch the end cell. An early roll goes straight over it, and it gets no mark. A later roll, from another stop, ends right on it.

<figure data-figure="stops"></figure>

That is why only the last cell of a roll is marked. Suppose you mark every cell the ball rolls over. Then the end cell is marked by the first roll that crosses it. The later roll that stops there finds it marked and skips it, and the answer comes out `false`.

When the ball can't stop on the destination, the search runs out of stops. The picture below shows that on the second example.

<figure data-figure="never-stops"></figure>

### Why it's correct

Every marked cell is the start or the end of a real roll from a marked cell. So a `true` is always a path the ball can follow.

Nothing is missed either. Any stop the ball can reach is at the end of a chain of rolls from the start. Each stop on that chain is marked and tried, so the next one is found too. Trying a stop once is enough, because the same four rolls always end on the same four cells.

### Cost

Take a maze with `m` rows and `n` columns. There are at most `m × n` stops, and each is tried once. Its four rolls cross at most `m` cells up and down and `n` cells left and right. So the time is O(m n (m + n)).

The marked set and the list hold each stop at most once, so the space is O(m n).
