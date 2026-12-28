The picking is easy. One ball of each colour is enough, because more balls only cost more time. So every answer is the length of a walk plus 3.

The walk is the hard part. A colour may be found in many places, and the best place for one colour depends on where we go for the others.

## Try every pick of three nodes

Suppose someone tells us which red, green and blue node to use. Then the shortest walk is settled:

- **Edges on the route** from `start` to `finish` are walked once. A tree has only one path between two nodes, so no walk avoids them.
- **Side edges** lead off the route to a pick. Each one is walked twice, there and back.

So `walk = route + 2 × side`, where `route` and `side` count edges. The simplest solution tries every red, green and blue node together.

The picture below does this on the fourth example. Watch the blue lines: two picks in the same branch share their side edges.

<figure data-figure="every-pick"></figure>

It is correct, because every pick is tried. But 20,000 nodes can hold about 300 billion picks, and each one can take up to `n` steps to count its side edges. That is O(n⁴) time in the worst case. The lists of side nodes take O(n²) space.

## Tree dynamic programming over colour sets

Most of those picks repeat the same question about the same branch. Hang the tree from `finish`, so every node has one parent, the next node on the way to `finish`. A node's **branch** is the node and everything below it.

**A parent doesn't need to know where a branch found its colours, only which colours it brings and how many edges that took.** There are only seven sets of colours: R, G, B, RG, RB, GB and RGB. So each node keeps a row of seven numbers, the fewest edges for each set.

A row starts with the node's own colour at 0 edges. Then we join each branch into its parent's row. Take a set the parent has and a set the branch brings. Together they make a bigger set, for the sum of their costs plus the edge between them:

- **A side edge** adds 2, there and back. We may also skip the branch, so the parent keeps its old costs.
- **A route edge** adds 1. It can't be skipped, because the walk comes from `start` along it. So the old costs are dropped.

Each branch must be complete before it joins. List the nodes outward from `finish` (breadth-first order) and go through that list backwards. This is tree dynamic programming: small answers from below build the one above.

The picture below joins one edge a step. Watch the last step, where the shortest walk takes blue from one branch and green from the other.

<figure data-figure="join-up"></figure>

In the code, a set is a number from 1 to 7, with one bit for each colour: 1 for R, 2 for G, 4 for B. Joining two sets is then `have | more`. This is called a bitmask.

### Why it's correct

Any walk enters a branch, collects some set there and leaves. If a branch got its set with more edges than needed, we could swap in the cheaper visit and nothing else would change. So the cheapest cost for each set is all a parent needs. Every way to combine the sets is tried.

### Near misses

**Walking there and back everywhere.** On `three-line-trap` the route has two edges. Counting each twice gives 7, but the answer is 5.

**Skipping the route.** If a route edge may be skipped, the walk forgets where it started. The second example then gives 5, not 6.

**Entering every branch.** Side branches are optional. Forcing the walk into all of them gives 12 on the fourth example, not 8.

**Going to the nearest missing colour.** On the fourth example, that finds green at node 2, then blue at node 4, two edges away. That takes 10, not 8. Blue at node 5 is further from node 2, but it's right beside `finish`.

### Cost

Each edge is joined once, and a join tries at most 7 × 7 pairs of sets. So the time is O(n). The rows hold 7 numbers for each node, which is O(n) space.

A breadth-first search over pairs of node and colours seen so far is linear too. It has at most 7 pairs for each node.
