## Recount the map after every operation

One new land cell can start an island, grow one, or link several into one. Looking at the cell alone doesn't tell you which.

The simplest way is to count again each time. Read the map cell by cell. When you reach land with no label, that is a new island. Flood out from it, giving one label to all the land it reaches. The number of floods is the number of islands.

The picture below runs this on the fourth example. Watch how little of the map changes at each step, and that every cell is read anyway.

<figure data-figure="recount"></figure>

This is correct, because each flood labels exactly one island. But every operation reads all `n × m` cells. With `k` operations that is O(k · n · m) time. On the largest map, 10,000 operations read 10 billion cells. The labels take O(n · m) space.

## Join islands with union-find

One operation changes one cell, so only the islands beside that cell can change. The new cell adds one island, its own. Then every separate island it touches is joined to it, and each join takes one away. So the count becomes the old count, plus one, minus the joins.

The hard part is the word "separate". Two land neighbours may be in the same island, linked by a path you can't see from here. We need a quick way to ask whether two cells share an island.

Give each land cell a parent, another cell of its island. One cell in each island is its own parent: the root. To find a cell's island, follow parents up to the root. Two cells share an island exactly when they reach the same root. To join two islands, point one root at the other. This is called union-find.

The picture below runs it on the same example. The cell at row `r`, column `c` gets the number `r * m + c`, so a parent is one number. At every step there are as many roots as islands. Watch the last two operations. Both cells touch two land cells, but one makes two joins and the other makes one.

<figure data-figure="join"></figure>

### Why nothing is missed

New land is the only thing that can link two islands, and it links only through its four sides. So checking those sides finds every join. After each join the two sides share a root, so a second neighbour in the same island finds equal roots and takes nothing away.

A cell that is already land is skipped before any of this. Its links were made when it first became land.

The tempting shortcut is to take one away for every land neighbour. The picture below runs it on `ring-closes`, where four cells fill a square.

<figure data-figure="every-side"></figure>

The last cell touches two land cells of one island. The shortcut counts that as two joins, and the count is one too low from then on.

### Cost

Each operation checks four sides, with two root lookups for each land neighbour. On the way up, `find` points each cell it passes at its parent's parent. This is path halving, a form of path compression, and it keeps later walks short. Joins here follow the order of the neighbours, not the size of the islands, so a lookup costs O(log k) on average over the whole run. A single one can be longer.

So the time is O(n · m + k log k), where `n · m` is for setting up the parent array. The array takes O(n · m) space. The Python and JavaScript versions keep a map from land cells to parents instead. They skip the setup and use O(k) space.
