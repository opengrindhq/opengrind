## Compare every pair of land cells

An island can bend and turn, and its outline bends with it. Following that line from start to end would take careful code. Counting is easier.

Every land cell has four sides. Four times the number of land cells is too many, though. Where two land cells touch, the side between them has land on both sides. It is inside the island, yet we counted it twice, once for each cell. So take away two for every touching pair.

To find the touching pairs, list the land cells and check every pair. Two cells touch when their rows and columns differ by 1 in total. In the picture below, watch how many of the checks find nothing.

<figure data-figure="every-pair"></figure>

The answer is right, because every shared side belongs to exactly one touching pair. But most pairs are far apart, and we check them all. With `L` land cells this takes O(L²) time and O(L) space for the list. A full grid of 10,000 land cells makes about 50 million pairs.

## Count open sides cell by cell

A land cell can only touch the four cells beside it. So there is no need to compare it with the rest of the island.

Look across each of its four sides. If there is water beyond, the side is on the outline, so add 1. If there is land beyond, the side is inside the island, so add nothing. If the grid ends there, the side counts too, because everything outside the grid is water.

The picture below does this on the last example, an L of three cells. Watch the tinted sides close into a ring around the island.

<figure data-figure="open-sides"></figure>

### Why it's correct

Every piece of the outline has land on one side and water on the other. So it belongs to exactly one land cell, and we count it once, when we visit that cell. A side with land beyond it is never counted, from either cell.

The order of the visits doesn't matter, so a plain scan over the grid is enough. We never have to follow the outline.

### Two mistakes to avoid

Leaving out the end of the grid loses real sides. On `[[1, 1]]` there is no water cell at all, so that mistake returns 0. The answer is 6.

Check that the neighbour is inside the grid before you read it. In Python, `grid[-1]` doesn't fail. It reads the last row, which may be land. On `[[0, 1]]` the cell above the land would then be the land itself, and that side is lost.

### Cost

Each cell is visited once, and each land cell has four sides to check. That is O(R · C) time for `R` rows and `C` columns. Only the total is kept, so it is O(1) space.
