## Recheck the grid after each hit

A brick can hang from the top row by a long chain of other bricks. Take one out, and you can't tell from its neighbours alone which bricks just lost their only path.

The simplest way is to look again after every hit. Remove the brick that was hit. Then search from every brick in the top row, moving up, down, left and right. A brick the search reaches is stable. Every other brick falls.

The picture below runs this on the first example. Watch the crosses: a brick that is hit or falls is gone for every later hit.

<figure data-figure="search-again"></figure>

The easy slip is to count the fallen bricks but leave them on the grid. The picture below shows it on `fallen-is-gone`. The second hit counts a brick that fell at the first.

<figure data-figure="left-behind"></figure>

Done right, this is correct, but each hit may search the whole grid. On the largest one, 40,000 hits times 40,000 cells is up to 1.6 billion cells read. That is O(hits · m · n) time, and O(m · n) space for the copy of the grid and the search.

## Reverse the hits and join groups

Taking a brick out can split one group of joined bricks into several. Finding the pieces is what forces a new search. Putting a brick back only ever joins groups, and joining is cheap.

All the hits are known before we start. So take out every hit brick first, then put them back, last hit first. **The bricks that reach the top row only once a brick is back are the ones that fell when it was hit.**

We need two things: which bricks are joined, and how big each group is. Give each brick a parent, another brick of its group. One brick in each group is its own parent: the root. The root also keeps the group's size. To join two groups, point one root at the other and add the sizes. This is called union-find.

One more point stands for the roof. Every brick in the top row is joined to it. So a brick is stable exactly when it is in the roof's group.

To undo a hit, note the size of the roof group. Put the brick back, and join it to its neighbours, and to the roof if it is in the top row. Then the number that fell is the growth, minus one for the brick itself.

The picture below runs the first example this way. Green bricks are already joined to the roof. Orange bricks reach it only at this step, so they are the ones that fell.

<figure data-figure="put-back"></figure>

### Why it's correct

Going backwards, some bricks hang loose on the grid. Going forwards, they had fallen by then. That makes no difference, because we count only the roof group, and a loose brick isn't in it. So after a hit is undone, the roof group holds exactly the bricks that were standing before that hit.

Two kinds of hit need care:

- **The brick had already fallen.** Put back, it doesn't reach the roof, and the group doesn't grow. Growth minus one is then -1, so take 0 instead. `fallen-is-gone` catches this.
- **The cell never held a brick.** Skip it. A brick put there would link bricks that were never joined. `mixed-hits` catches this.

### Cost

Setting up joins each brick with the one above it and the one on its left. Each hit then makes at most five joins. Every join looks up two roots.

A lookup points the bricks it passes closer to the root, and the smaller group always goes under the larger. Together these make a lookup take close to constant time on average, written α(m · n). It is below 5 for any grid you could store.

So the time is O((m · n + hits) · α(m · n)). The parents, the sizes and the copy of the grid take O(m · n) space.
