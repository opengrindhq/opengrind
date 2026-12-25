## Explore from each query's start station

The cheapest walk is often not the shortest one. A walk may leave the direct route, cross another link and come back. So which links should it use?

Look at what one more link does to the cost. AND keeps a bit only where both numbers have it. So a link can clear bits of the cost, but never set one. **Using one more link never makes a walk cost more.**

The picture below shows this on `detour-trap`. The direct route uses the first two links. Watch what the third link does, although it leads nowhere.

<figure data-figure="detour"></figure>

So let the walk use every link it can reach. It crosses each one, comes back, and ends at `t`. Coming back uses the same weight again, which changes nothing. No walk from `s` can use any other link, so none costs less.

Call a set of stations linked to each other a piece. The simplest method answers one query at a time:

- Search from `s` to find its whole piece.
- If `t` was not reached, the answer is -1.
- If it was, AND the weights of all links in the piece.

The picture below runs this on the fourth example. Compare the rows of the grid.

<figure data-figure="each-query"></figure>

It is correct, but it finds the same pieces over and over. Each query reads up to `n` stations and all `m` links, so `q` queries take O(q × (n + m)) time. With 100,000 of each, that is about 20 billion steps. The lists of neighbours take O(n + m) space.

## Merge stations with a union-find that keeps the AND

The answer depends only on the piece, not on which two of its stations we ask about. **So work out one cost for each piece, once, and let every query read it.**

At the start, each station is a piece of its own. Read the links one at a time. Every station points at a parent, and a station that is its own parent is a root. The root names the piece and keeps its cost. This structure is called union-find.

For a link of weight `w`, follow parents from both ends to their roots:

- **Two different roots:** point one at the other. The new cost is both old costs AND `w`.
- **The same root:** nothing merges, but a walk can use this link too. AND `w` into the cost.

The picture below reads the five links of the fourth example. Watch the last one. It joins no new station, yet it lowers the cost.

<figure data-figure="merge"></figure>

A piece with no links needs a starting cost that changes nothing. That is a number with every bit set. Weights are at most 100,000, which fits in 17 bits, so the code starts at 131,071. Starting at 0 would make every cost 0.

Now each query needs only two roots, as the next picture shows.

<figure data-figure="answer"></figure>

### Why nothing is missed

Every link is ANDed into the cost of its own piece, and a merge carries both old costs along. So at the end, a root keeps the AND of all the links in its piece. We showed that no walk there can cost less, and one walk costs exactly that.

Two shortcuts look close and fail. The lightest link is not the answer: on `lightest-trap` the weights are 3 and 5, but 3 AND 5 is 1. The shortest route is not enough either: on `detour-trap` it costs 7, and the answer is 1.

### Cost

Finding a root walks up the parents. The code points each station it passes at its grandparent, so later walks are shorter. That keeps the average at O(log n) for each find, and in practice it is a step or two. With `m` links and `q` queries, the total is O(n + (m + q) log n) time. The parents and costs take O(n) space.
