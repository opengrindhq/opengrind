## Shortest path over the resting places

A long roll and a short roll are both one move, but they don't cost the same. This question counts cells, so the way with the fewest rolls may not be the shortest.

The ball only chooses a direction where a roll has ended. So the places worth searching are the start and those stops. Each stop leads to at most four others, and each roll costs the cells it covers.

### Why the first distance isn't enough

A natural first try takes the stops in the order they are found. It adds up the cells, and writes a distance on each stop once. This is a breadth-first search, so the first distance on a stop comes from a way with the fewest rolls.

The picture below runs it on the first example. `∞` marks a cell where no roll has stopped yet. Watch the cell marked `end`.

<figure data-figure="first-kept"></figure>

The end cell gets 8 first, from rolls of 3, 2 and 3 cells. A way with four rolls gets there in 3 + 1 + 1 + 1 = 6. By then the 8 is written, so the search ignores the better way.

### Take the smallest distance first

Two changes fix it. A distance may fall when a shorter way turns up. And the next stop to take is the waiting one with the smallest distance, not the oldest.

Then the stop we take is always settled. Any other way to it goes through a stop that is still waiting, at least as far away. More rolls only add cells.

The picture below runs the same maze again. The end cell still gets 8 first, but it has to wait. A stop at 5 is taken before it, and a roll from there lowers it to 6.

<figure data-figure="smallest-first"></figure>

This is Dijkstra's algorithm. The waiting stops sit in a priority queue, a list that always hands back its smallest item. In code it is usually a heap.

When a distance falls, the old, longer entry stays in the heap. If it comes out later, its number is bigger than the distance written on that stop, so skip it.

### When to stop

Return when the destination is taken, not when it first gets a distance. On the first example, returning too early gives 8.

A roll that goes over the destination writes nothing there. If no roll ever stops on it, the heap runs empty and the answer is -1. That happens in the last example: the ball rolls over the destination both ways, and stops only in the four corners.

### Cost

Take a maze with `m` rows and `n` columns. There are at most `m × n` stops, and each is rolled from once. Its four rolls cross at most `m` cells up and down and `n` cells left and right. That is O(m n (m + n)) time.

Each stop adds at most four entries to the heap. Adding them and taking them out costs O(m n log(m n)) more.

The distances and the heap take O(m n) space.
