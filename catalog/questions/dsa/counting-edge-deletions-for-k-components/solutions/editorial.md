## Try every set of edges

Very different sets of deletions can leave the same number of components. So we can't count them by how many edges go.

The safe way is to try them all. Delete a set, then start with every vertex as its own piece. Each remaining edge that joins two pieces makes them one. Count the set if exactly `k` pieces are left and something was deleted.

The picture below does this for the second example, three vertices and one piece. Each step tries another set and writes how many pieces it leaves.

<figure data-figure="every-set"></figure>

It is correct, because no set is skipped. But `n` vertices have `n(n - 1)/2` edges, and each edge doubles the number of sets. Seven vertices already have over two million. The time is O(2^(n²/2) × n²), and the space is O(n²) for the list of edges. With 100 vertices this never ends.

## Split off the component of vertex 1

Deleting a set of edges is the same as choosing which edges stay. So we can count graphs instead: how many graphs on `n` numbered vertices have exactly `k` pieces?

Look at vertex 1. In every graph it sits in exactly one piece. If we know how big that piece is, the rest of the graph is a smaller problem. That works for two counts, one after the other.

### First, connected graphs

All graphs on `size` vertices are easy to count. Each possible edge is there or not, so there are 2^(size(size - 1)/2).

Some of those are split: vertex 1 cannot reach everyone. Say its piece has `piece` vertices. Three choices make such a graph:

- **Who is in the piece.** Vertex 1 is in already, so pick `piece - 1` partners from the other `size - 1` vertices. The number of picks is a binomial coefficient, the count of ways to choose a few things from many.
- **How the piece is joined.** It must be connected. We have that count already, because the piece is smaller than `size`.
- **How the others are joined.** In any way at all, as long as no edge reaches the piece.

Multiply the three, and take the result away. After every size from 1 to `size - 1`, only connected graphs are left. Counting everything and taking away what doesn't fit is called inclusion-exclusion.

The picture below fills the counts up to four vertices. Watch the green box shrink as each kind of split graph leaves it.

<figure data-figure="connected"></figure>

### Then, graphs with exactly k pieces

Split off vertex 1's piece again. This time its size can be anything up to `size`, and the others must form exactly one piece fewer. So each box of a table, `ways[size][pieces]`, adds up products of smaller boxes. Filling a table from smaller answers is dynamic programming.

The picture below fills the table for the first example. Watch the two rows on top: the lower one shows what each size of vertex 1's piece adds.

<figure data-figure="pieces"></figure>

The answer is 4 + 3 + 12 = 19. If `k` is 1, one last step remains: subtract the untouched graph, which deletes nothing. That turns 38 into 37 for four vertices.

### Why nothing is counted twice

Each graph has one piece that holds vertex 1, and that piece has one size and one set of members. So the graph is counted under that choice and no other.

Fixing vertex 1 is what makes this true. Suppose we pick the piece from all the vertices instead. Then a graph with two pieces is counted once for each of them. With `n = 5` and `k = 2`, that mistake returns 460, but the answer is 230.

### Cost

The table has about `n × k` boxes, and each adds up to `n` products. That is O(n² k) time, well under a million steps. The connected counts take only O(n²). The choices and the table hold at most about `n²` numbers each, so the space is O(n²).

Every sum and product is taken modulo `m` along the way, so the numbers stay small. A subtraction can drop below zero, so add `m` back where the language needs it.
