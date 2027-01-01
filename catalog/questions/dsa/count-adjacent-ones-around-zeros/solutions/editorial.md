## Compare every zero with every one

The answer is a count of pairs: a 0 and a 1 that touch. The grid can hold up to a million cells, and the hard part is finding those pairs without checking too many.

The simplest way is to check them all. List the zeros and the ones. Two cells touch when they are one step apart, so their rows and columns differ by 1 in total.

The picture below does this on the last example. Watch how many boxes get crossed out.

<figure data-figure="every-pair"></figure>

No pair is skipped, so the answer is right. But most pairs are far apart. A grid of `N × M` cells can hold half zeros and half ones, which makes O(N²M²) pairs. At 200,000 cells that is 10 billion checks. The two lists take O(NM) space.

## Check each zero

A zero can only be touched by the cells right beside it, and there are at most four. So there is no need to compare it with the rest of the grid.

Visit every cell. Pass over the 1s. At each 0, look up, down, left and right, and add 1 to the total for every 1 you find.

The picture below runs this on the same example. Watch the tinted sides. Each one has a 0 on one side and a 1 on the other.

<figure data-figure="look-around"></figure>

### Why it's correct

Every touching pair has exactly one zero in it. We find the pair when we visit that zero, and at no other time. So no pair is missed, and none is counted twice.

One 1 can still add to the total several times. In the picture, the 1 in the top right corner touches two zeros, so it counts for both. Counting each 1 only once would return 3 there, and the answer is 4.

### Two mistakes to avoid

Looking only right and down loses pairs. On `[[1], [0]]` the 1 is above the zero, so that shortcut returns 0. The answer is 1.

Check that a cell is inside the grid before you read it. In Python, `grid[i][-1]` doesn't fail. It reads the last cell of the row. On `[[0, 1, 0, 0, 1, 1]]` a check that lets column -1 through makes the first zero count the 1 at the far end, and the result is 4 instead of 3.

### Cost

Each cell is visited once, and a zero needs at most four looks. That is O(NM) time. Only the total is kept, so it is O(1) space.
