## Flood fill on a finer grid

A cell with a line in it holds two pieces, and a blank cell holds one. Adding those up for the first example gives 6, but the answer is 3. Pieces in neighbouring cells touch, so one region can spread over many cells.

A flood fill finds things that touch. It starts at one square and spreads to every open square it can reach through a side. But here a line runs through the middle of a cell, so a cell is not one open square or one wall.

So look closer. Turn each cell into a block of 3 by 3 small squares, and turn the drawn line into wall along the block's diagonal. The picture below does this for the first example, one cell at a time.

<figure data-figure="blow-up"></figure>

Now count as you would count islands. Read the small squares row by row. An open square that no flood has reached starts a new region. Flood that region at once, so none of its squares can start another.

<figure data-figure="flood"></figure>

### Why three by three

A block of 2 by 2 looks big enough, but it is not. In two slashes side by side, the open squares between the lines then meet only at a corner. The flood can't step through a corner, so it counts one region twice. On `slash-row-then-blank` a 2 by 2 block returns 3, but the answer is 2.

With 3 by 3, every side of a cell has its middle square open. That square touches the middle square of the next cell, so regions always join across a border. The walls still stop the flood, because it never steps diagonally.

### Cost

There are `9n²` small squares. Each one joins a flood at most once, so this is O(n²) time and O(n²) space.

## Four triangles and union-find

Nine squares for each cell are more than we need. A line always runs along one of a cell's two diagonals. So cut every cell along both, into four triangles: top, right, bottom and left. No line runs through a triangle, so each triangle lies in exactly one region.

<figure data-figure="pieces"></figure>

Now we only need to know which triangles belong together. There are two kinds of touching pairs:

- **Inside a cell**, the character decides, as the picture above shows.
- **Across the border between two cells**, the two facing triangles always join. The right triangle of a cell meets the left triangle of the next cell. The bottom triangle meets the top triangle of the cell below.

Start with every triangle as a group of its own, and count the groups. Each join of two different groups takes one off the count.

The word "different" matters. Two triangles may already be linked through other cells, and then a join must not lower the count. Union-find answers that. Each triangle has a parent in its group, and the one that is its own parent is the root. Two triangles are in one group exactly when their parents lead to the same root. To merge two groups, point one root at the other.

The picture below runs it on the first example. Triangle numbers go clockwise from the top of each cell: `4 * (i * n + j) + side`. The small boxes are the pairs to join, and none sits on a drawn line. Watch the last join too.

<figure data-figure="links"></figure>

### Why the count is right

We only join triangles that touch with no line between them, so a group never crosses a line. And we miss no link: in a blank cell, joining the top to the other three already puts all four in one group. So two triangles end in one group exactly when a chain of touching triangles links them. That is what it means to be in one region.

The last step shows the trap. If you take one off for every join, without comparing roots, the first example returns 2 and `blank-pair` returns 0.

Mixing up the two diagonals is the other common slip. On `back-diagonal`, pairing a backslash's triangles as if it were a slash returns 3, but the answer is 2.

### Cost

There are `4n²` triangles, and at most five joins for each cell. On the way to a root, `find` points each triangle it passes at its parent's parent, which keeps later walks short. The joins don't compare group sizes, so a lookup costs O(log n) on average over the whole run. The time is O(n² log n), and in practice close to n². The parent array takes O(n²) space.

For `n` up to 30 both approaches are fast. This one keeps 4 numbers for each cell in place of 9 squares.
