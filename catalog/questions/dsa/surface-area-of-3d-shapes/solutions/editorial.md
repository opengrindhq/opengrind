## Count the exposed faces of each tower

A single tower is easy to count. The hard part is where towers touch: some faces are glued together, and those must not count.

We could look at every cube on its own and check its six faces. That is correct, but a tower of 50 cubes needs 300 checks. Its height alone can tell us what each side adds, so whole walls are quicker.

Start with one tower. Its cubes are glued to each other, so it has only one top and one bottom. Those add 2, whether it is 1 high or 50 high. Its four sides are walls, and each wall has as many faces as the tower is high.

Now put a second tower beside it. The picture below shows the wall between a tower of three cubes and a tower of one.

<figure data-figure="shared-wall"></figure>

The shorter tower covers the wall up to its own height. Only the part above it shows. So a side adds the tower's height minus the neighbour's height, and never less than 0:

`exposed = max(0, v - neighbour)`

Here `v` is the height of the tower we are on. When nothing stands on a side, the neighbour's height is 0 and the whole wall shows. That covers empty cells and the edge of the grid alike.

The picture below runs this on the third example. Each step looks from one tower to one neighbour, and writes the faces that show in the list. Watch the tower of height 1: two of its walls are covered completely, so they add 0.

<figure data-figure="count-walls"></figure>

The three towers add 9, 4 and 13, which makes 26.

### Why nothing is missed or counted twice

Every face belongs to exactly one cube, and so to one tower. We count each tower's top, bottom and four walls once, so no outside face is missed and none is counted twice.

Take the wall between two towers. From the taller one we count the part that rises above the shorter one. From the shorter one we count 0. A glued face is counted from neither side.

This is why the 0 matters. Without `max`, the shorter tower would add a negative number and cancel the faces the taller one just counted. On `[[1, 3], [2, 1]]` that slip returns 22, but the answer is 28.

Empty cells need care too. An empty cell has no top and no bottom. Adding 2 for every cell gives 2 on `[[0]]`, where the answer is 0.

### Cost

There are `n × n` cells, and each looks at four neighbours. That is O(n²) time, however tall the towers are. We keep only the total, so the extra space is O(1).
