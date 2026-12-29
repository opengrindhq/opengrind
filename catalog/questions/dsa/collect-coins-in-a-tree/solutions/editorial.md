## Try every start

You choose where to start and where to stop. Both choices change the number of moves, and the tree doesn't say which are good.

So begin with one fixed start. Some edges have a coin past them, and the walk needs exactly those. Going out on an edge and coming back costs two moves.

The walk may stop at its last coin, though. The way back from there is never walked. To save the most, make the farthest coin the last one. The moves are `2 × needed - once`, where `once` is the distance to that coin.

Now do this for every start and keep the smallest result. The picture below does it on a tree of four nodes, with coins at 1 and 2. Watch how `needed` and `once` change with the start.

<figure data-figure="every-start"></figure>

The best starts here are the two coins. Starting at node 3 is worst: it holds nothing, and its own edge is one more to cross.

Each start walks the whole tree. That is O(n²) time and O(n) space. With 100,000 nodes it is about 10 billion steps, which is too slow.

## Trim the tree and measure its longest path

First, make `needed` the same for every start. A leaf is a node with one link. A leaf without a coin is never worth visiting, so take it off. Its neighbour may then become a leaf without a coin, so take that off too.

The picture below does this on the example from the top of the page. Watch node 6: it goes only after node 7 has gone.

<figure data-figure="trim"></figure>

Now every leaf holds a coin. So every edge left has a coin on both sides, and any walk must cross it. If no node holds a coin, there is nothing to visit, so the code returns 0 before trimming.

Which of these edges can be crossed only once? The picture below compares three walks on the trimmed tree.

<figure data-figure="once-or-twice"></figure>

The edges between the first and last node of the walk are crossed once. Every side trip is crossed twice. So put the two ends as far apart as possible, at the ends of the longest path. The length of that path is called the diameter.

The answer is `2 × edges_left - diameter`.

### Find the longest path

Two breadth-first searches find it. A breadth-first search visits the nearest nodes first, so the last node it takes is a farthest one. In a tree, that node is always an end of some longest path. A second search from there measures the path.

<figure data-figure="two-walks"></figure>

### Why no walk is shorter

Take an edge that is not between the walk's two ends. Both ends are on the same side of it, so each crossing must be undone. It is crossed at least twice. Only the edges between the ends can be crossed once, and there are at most `diameter` of them.

Two slips give a wrong answer. Doubling every edge returns 4 on `coins = [1, 0, 1]` in a line, where one walk across takes 2. Measuring the longest path before trimming counts edges the walk never uses. On the example in the pictures, that gives 3 instead of 5.

### Cost

Each node is taken off at most once, and each search visits a node once. A tree has `n - 1` edges, so all of this is O(n) time. The neighbour lists, the counts and the distances take O(n) space.
