## Search the limit, then flood

A route is only as good as its worst step, and you can't see that step until the route is finished. A step that looks cheap now may lead to a huge one later.

Trying every route is hopeless, because a grid can have far too many. Adding up the steps doesn't help either. In the fourth example, `[[1, 7, 4], [3, 6, 2]]`, the route with the smallest total takes steps of 2, 3 and 4. Its effort is 4, but the answer is 3.

So turn the question round. Pick a limit first, then ask: can we reach the bottom-right corner using only steps of that size or less? That is a yes or no question, and it is easy to answer.

Start at the top-left cell. Reach every neighbour whose step is within the limit, then look round each of those cells in turn. A queue holds the cells still to look round. This is a breadth-first search, or a flood.

The picture below floods the fourth example under limits 3, 1 and 2. We will see in a moment why those three. Watch limit 3 go up from 6 to 7, because the straight step from 6 to 2 is too big.

<figure data-figure="flood"></figure>

If the flood ends without the corner, every step out of the reached cells is over the limit. So no route works.

### Which limits to try

We want the smallest limit that works. Trying 0, 1, 2 and so on would find it, but the answer can be close to a million.

A bigger limit allows every step a smaller one did, and maybe more. So if a limit works, every bigger limit works. If a limit fails, every smaller limit fails. One flood in the middle settles a whole side.

Keep two limits, `low` and `high`, with the answer always between them. Start `low` at 0. Start `high` at the tallest height minus the lowest, since no step can be bigger. Then flood with the middle limit, `mid`.

- If the corner is reached, move `high` onto `mid`, which may be the answer.
- If it isn't, move `low` to `mid + 1`.

Stop when `low` and `high` meet. The picture below shows the same three floods, one per step, with the settled limits crossed out.

<figure data-figure="halve-limits"></figure>

Halving a range of possible answers like this is called binary search on the answer.

### Why nothing is missed

A limit is crossed out because it fails, or because a smaller one also works. The smallest limit that works is neither, so it is never crossed out.

### Traps

A route may need to go up or left. In `detour-up`, moving only right and down gives 4, but the answer is 3.

A step equal to the limit is allowed. In `flat-bump`, the answer is 0, because a route stays on the 4s all the way. Asking for steps smaller than the limit returns 1.

### Cost

One flood looks at each cell and its four neighbours at most once each, so it takes O(R·C) time for R rows and C columns. The range of limits halves each time. It holds at most a million limits, so about 20 floods are enough. If maxH is the largest height, the total is O(R·C·log(maxH)) time.

The reached cells and the queue take O(R·C) space.
