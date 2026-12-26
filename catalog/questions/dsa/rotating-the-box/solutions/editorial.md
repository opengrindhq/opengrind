## Turn, then let stones fall

Turning the crate is only index work. The hard part is knowing where each stone stops, because that depends on what is below it.

The simplest way is to act it out. First build the turned crate: the cell at row `r`, column `c` moves to row `c`, column `m - 1 - r`. Then sweep over every cell. A stone with an empty cell just below it moves down one row. Keep sweeping until a sweep moves nothing.

The picture below runs this on the fourth example. Watch the lower stone of the left column: it needs two sweeps to reach the floor, two rows away.

<figure data-figure="sweeps"></figure>

This is correct, because it copies what gravity does. But a stone can fall `n - 1` rows, and each sweep moves it only one. So there can be `n` sweeps, and each reads all `m × n` cells. That is O(m n²) time. For a crate of 500 by 500, it is about 125 million cell reads. The turned crate takes O(mn) space.

Most of those reads find nothing to do. We would rather send each stone straight to its resting place.

## Scan each row from the right

Look at one row of the crate before the turn. After the turn it is a column, and its right end is at the bottom. So falling down means sliding right along the row, and rows never affect each other.

What stops a stone is always to its right. If we read the row from the right, we have already met everything that could stop the next stone. We don't need to remember all of it. One number is enough: the furthest column to the right that the next stone can reach. Call it the landing spot, `free_spot` in the Python code.

It starts at the right end of the row, `n - 1`. Then each cell does one of three things:

- An empty cell changes nothing.
- An obstacle stays in its column. The next stone can't pass it, so the landing spot becomes the column just left of the obstacle.
- A stone goes to the landing spot. The next stone will rest on it, so the spot moves one column left.

The picture below walks the same example. The orange cell is the landing spot, shown in both crates. Grey cells have been read, and their stones have already moved. Watch it jump past the obstacle, then step left after each stone.

<figure data-figure="one-walk"></figure>

Each answer is written straight into the turned crate. A stone from row `r` that lands at column `free_spot` goes to row `free_spot`, column `m - 1 - r`.

### Why it is correct

Every cell between a stone and the landing spot is empty once the stones to its right have settled. So the stone can slide that far. It can go no further, because the next cell is an obstacle, a settled stone or the floor.

The direction of the walk matters. Read from the left, a stone comes up before the obstacle that should stop it. On the row `["#", "*", "."]` it would go to the right end, past the obstacle.

The obstacle's reset matters too. Without it, the same row goes wrong in the same way.

### Cost

Each cell is read once, with constant work, so this is O(mn) time. The new crate takes O(mn) space. Besides that, we keep only a few numbers.
