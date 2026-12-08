## Search from each empty room

Take one empty room. Run a breadth-first search outward through open cells, where walls block the way, until a gate is reached. The number of steps at that point is the room's distance. Do this for every empty room.

This is correct, because breadth-first search finds the nearest gate. But each empty room repeats a search that covers much of the grid. With up to 62,500 cells, that is about 62,500 searches of up to 62,500 cells each: O((m * n)^2) time, O(m * n) space.

## One search from all gates

Turn the question around. Instead of asking each room where its gates are, let the gates send out waves all at once. Put every gate in a queue at distance zero. Then take rooms off the front of the queue. Each empty neighbour of a room gets the room's distance plus one, and joins the back of the queue.

Breadth-first order matters. Every room at distance one is queued before any room at distance two, and so on. So the first time a room is reached, it is reached by a shortest walk, and it is never changed again. Because a room is set only once, every cell is queued at most once.

The time is O(m * n) and the space is O(m * n) for the queue.

## Walk through

Take example 1, a 3 by 4 grid with gates at the top left and at row 1, column 3. The first wave gives distance 1 to the rooms next to a gate: row 0 column 1, row 1 column 0, row 1 column 2, and row 2 column 3. The second wave gives distance 2 to row 0 column 2, row 2 column 0 and row 2 column 2. The last wave gives row 2 column 1 distance 3. The result is `[0, 1, 2, -1]`, `[1, -1, 1, 0]`, `[2, 3, 2, 1]`.
