## Breadth-first search over a box

Treat every square as a node, and each knight move as an edge. The fewest moves from the origin to a target is the shortest path in this graph, so breadth-first search finds it. Breadth-first search visits squares in order of how many moves they are from the origin. So the first time the target comes off the queue, its move count is the fewest possible.

The board is endless, so the search needs a limit. Any route to a target inside the limits stays only a few squares outside the box spanned by the origin and the target, so the search keeps to a box a few squares wider than that. Each square is visited once.

The box has at most about 25,000 squares for any target inside the limits, and each square has eight moves. So the time is O(w * h) and the space is O(w * h) for the distance table, where `w` and `h` are the box sides.

## Walk through

Take example 2, the target `(1, 0)`. Breadth-first search starts at `(0, 0)`. Its eight moves reach squares such as `(2, 1)` and `(-1, 2)` at one move. The second layer includes `(0, 2)` and `(3, -1)`, and each of those is one knight move from the target. So the target first appears in the third layer, and the answer is 3.
