## Try every rectangle

A grid holds rectangles of many sizes, and they overlap. Counting by eye, it is easy to miss one or count one twice. We need a fixed way to name each rectangle.

Its four edges do that. Here an edge is a line of the grid, and the border counts. A grid with `rows` rows has `rows + 1` horizontal edges. One with `cols` columns has `cols + 1` vertical edges.

Every rectangle has one bottom, one top, one left and one right edge. Pick those four, with the top above the bottom and the right after the left, and you get exactly one rectangle. So four loops can try every choice and add one each time.

The picture below runs this on a grid of four rows and one column. Watch the table: each pair of horizontal edges turns green once.

<figure data-figure="every-rectangle"></figure>

It is correct, but it visits rectangles one at a time. That is O(rows² × cols²) time and O(1) space. The largest grid holds about 2.5 quadrillion rectangles, so this never finishes.

## Count each size

Rectangles of one size can be counted together. A height of `h` can start in `rows - h + 1` rows, or it sticks out at the bottom. A width of `w` can start in `cols - w + 1` columns. Multiply the two to get the places for that size.

The picture below does this for two rows and five columns.

<figure data-figure="every-size"></figure>

Each rectangle has one size and one place, so it is counted once. The `+ 1` matters: without it, the last place is lost, and even a grid of one cell gives 0.

There are `rows × cols` sizes, so this takes O(rows × cols) time and O(1) space. The largest grid still needs 100 million steps, which is too slow in Python.

## Use a formula

Go back to the four loops, but watch one pair of horizontal edges at a time. The picture below uses two rows and five columns again. Compare the green columns.

<figure data-figure="same-column"></figure>

Every column fills completely. The left and right edges can be picked freely, whatever the bottom and top are. So the total is the number of horizontal pairs times the number of vertical pairs.

Now count the pairs without a loop. With `n` edges, each one goes with `n - 1` others. That counts every pair twice, so there are `n × (n - 1) / 2` pairs.

<figure data-figure="count-pairs"></figure>

In code, `horizontal` is `(rows + 1) × rows / 2` and `vertical` is `(cols + 1) × cols / 2`. The answer is their product. A pair picked from a set, with order ignored, is called a combination.

### Why it is right

Each rectangle has one pair of horizontal edges and one pair of vertical edges, so none is missed. Two different choices give different rectangles, so none is counted twice.

Two slips break it:

- **Leaving out a border edge.** Count `rows` and `cols` edges instead of one more each way, and a column of two cells gives 0. The answer is 3.
- **A 32-bit total.** Each pair count fits in 32 bits, but their product may not. For 1,000 rows and 1,000 columns it is 250,500,250,000. In C++ and Java, make the counts 64-bit before multiplying them.

### Cost

The formula takes a few multiplications, whatever the size of the grid. That is O(1) time and O(1) space.
