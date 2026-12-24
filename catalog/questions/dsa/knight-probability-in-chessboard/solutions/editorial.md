## Try every path

One jump is easy: count how many of the eight targets are on the board, and divide by eight. The trouble starts with the second jump. The knight now stands on a new square, and that square may keep more jumps or fewer.

So follow every path. Write a function that asks one question: from this square, with this many jumps left, how likely is the knight to stay on? With no jumps left the answer is 1. Otherwise add up the answers of the squares it can reach, and divide by 8. A jump off the board adds nothing.

The picture below runs this on the fourth example, a 4 by 4 board with two jumps from the corner. Watch the last column: some squares turn up twice.

<figure data-figure="every-path"></figure>

It is correct, because every path is followed. But each jump can multiply the paths by up to 8, so the time is O(8^k). With 100 jumps it never finishes. The space is O(k), for the calls that are open at once.

## Track the chance of each square

In the tree, two paths met on the square `(0, 0)`. From there on, both have the same eight jumps and the same chances. So there is no need to keep them apart. Add their chances into one number for that square.

That gives the whole method. Keep a board that holds, for each square, the chance that the knight is there now. To make a jump, start a new board of zeros. Each square splits its chance into eight equal shares and adds a share to every square it can reach. A share that jumps off the board is added nowhere.

The picture below does this on the same example. Watch the third square that passes its chance on: its share lands on squares that already hold one, and the two add up.

<figure data-figure="spread"></figure>

This is dynamic programming on probabilities, one move at a time: the board after each jump is worked out only from the board before it.

### Why it is correct

Before the first jump the board is right: the start holds 1. Say it is right after some jump. The knight can reach a square only from a square a knight's jump away, and it takes that jump one time in eight. So adding those eighths gives the exact chance for the next board. At the end, the knight is on one square at most, so the chances add up.

Two slips break it:

- **Using the first jump's chance every time.** The number of safe jumps changes with the square. On a 5 by 5 board, all eight jumps from the centre are safe. The shortcut says 1 for two jumps, but the answer is 0.375.
- **Writing into the board you are reading.** A square later in the same jump would pass on a chance that has only just arrived. Use a second board.

### Cost

Each jump looks at `n²` squares and tries eight moves from each, so the time is O(k · n²). For the largest input that is about 500,000 moves. Two boards are kept at a time, so the space is O(n²).
