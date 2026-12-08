## Flood fill on a finer grid

Blow each cell up into a 3 by 3 block of small squares. A slash fills the three squares along its diagonal with wall, and a backslash fills the other diagonal. A line splits its cell into two parts, and two open squares that touch side to side are in the same region.

Count the regions with a flood fill. Scan the block for an open square you have not visited, flood out from it to everything you can reach, and add one to the count. Every open square gets visited once.

The block is nine times the size of the grid, so this is O(n²) time and space. For n up to 30 it is fast, so it is a fine answer in an interview. It is just more work than it needs.

## Four triangles and union-find

Split every cell into four triangles, one for each side: top, right, bottom and left. A slash joins top with left and bottom with right, so it leaves two separate pairs. A backslash joins top with right and left with bottom. A space joins all four.

Triangles on either side of a cell edge always join, because a line never crosses an edge at its middle. So join each cell's right triangle to its right neighbour's left triangle, and its bottom to the top of the cell below.

Start with every triangle in its own group and the count at four per cell. Each time two different groups merge, take one off the count. The count left at the end is the number of regions. Union-find keeps each merge close to constant time, so the work is O(n²) time and O(n²) space.

Walk through `["/ ", "\\ "]`. Four cells give 16 triangles, so the count starts at 16. The merges leave three groups: the top-left corner of the slash on its own, the lower-left corner of the backslash on its own, and one large group holding everything else.
