## Breadth-first search that notes every way in

One shortest route is not enough here. We need all of them, and none that is longer.

The simplest way is to follow every route from the start. The knight has up to 8 jumps from each square, so six moves already allow up to 8⁶ = 262,144 routes. Most of them wander, and until some route reaches the target we can't tell how long the shortest is.

Many of those routes pass through the same squares. So look at squares, not routes. For each square, ask two things: how few moves reach it, and which squares it is reached from in that many moves.

Search outward from the start. Take the start first, then every square one move away, then every square two moves away. This is **breadth-first search**. Because nearer squares are taken first, the first time a square is reached gives its fewest moves.

The key is what to do when a square is reached again in the same number of moves. That way in is just as short. So note both squares it was reached from.

The picture below is the fourth example, on a board of 3 by 3. Its first two calls ask about the centre, where the knight is stuck. Then it searches from corner 0. Watch square 8: 1 reaches it first, and then 3 reaches it in the same number of moves.

<figure data-figure="search"></figure>

Now each answer is easy to read off:

- `shortest_length` is the target's number of moves. It is still -1 if the target was never reached.
- `shortest_path` walks back from the target, following the first note in each square, then reverses the list.
- `all_shortest_paths` does the same walk, but follows every note.

The picture below follows every note back from 8. The walk splits where a square has two notes.

<figure data-figure="walk-back"></figure>

On a bigger board, squares in the middle have several notes too, and each split multiplies the routes. From corner to corner of a full 8 by 8 board there are 108.

### Why it finds all of them, and only them

On a shortest route, each square is one move further from the start than the square before it. So the square before it is always in its note, and no shortest route is lost.

Every note leads exactly one move nearer the start. So each walk back takes the same number of steps, and none can get stuck or come out longer.

### Traps

- **Note every way in, not just the first.** With one note in each square, `corner-to-corner-8x8` gives 1 route in place of 108.
- **Only note a square one move nearer the start.** Note every square that jumps here, and on `example-2` the walk goes round in circles and never ends.
- **Check the row and the column.** A jump off the right edge can still give a number on the board. Check only the number, and `example-1` finds a 2-move route that no knight can make.
- **Start each call fresh.** Keep the notes from an earlier call, and `example-1` lists the same routes again and again.

### Cost

Each call takes each square at most once and tries 8 jumps from it. That is O(rows × cols) time, at most 64 × 8 = 512 jumps. Listing the routes then adds time for every square in every route returned.

The moves take one number a square, and a square has at most 8 notes. So the search uses O(rows × cols) space, and the returned routes come on top.
