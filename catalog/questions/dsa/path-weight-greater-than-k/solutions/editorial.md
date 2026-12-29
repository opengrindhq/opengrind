## Try every path

The longest edge out of a vertex can lead to a short path. In the picture below, the longest edge at every step gives 3 + 5 + 1 = 9. Another path from the same start has length 11.

So we can't pick edges one at a time. With at most ten vertices, we can try every path instead. Step to a neighbour, go as far as possible, then step back and try the next way.

A path can't visit a vertex twice, so mark each vertex while the path uses it. **Free it when the path steps back, because other paths may need it.** This is depth-first search with backtracking.

Watch the blue vertices in the picture. A vertex is used, freed, and used again by a later path.

<figure data-figure="every-path"></figure>

The search can stop at the first path longer than `k`. A path may end anywhere, so that one is enough.

### When a mark stays on

The picture below runs the same search without freeing anything. The first path goes the long way round and marks every vertex it passes. The one edge that gives the answer is then blocked.

<figure data-figure="never-freed"></figure>

### Cost

If every two of the ten vertices are joined, there are 986,410 paths from the start. Each step also scans the `n` vertices for a neighbour. That is O(n!) time in the worst case. The grid of edge lengths takes O(n²) space.

## Keep the longest path for each visited set

Look back at the last step of the first picture. Two paths had visited the same vertices and stood at the same vertex. One was 8 long and the other 11.

**Two paths like that can go on in exactly the same ways.** Whatever the shorter one does next, the longer one can do too, and it stays ahead. So only the longer one is worth keeping.

So we keep one number for each pair: the set of visited vertices, and the vertex the path stands at. The number is the length of the longest such path.

In the picture below, a row is a set and a column is where the path stands. Each step extends one path by one edge. Watch for the two paths that land in one box.

<figure data-figure="visited-sets"></figure>

Earlier in the picture, row {0, 1, 2} holds 6 and 7. The 7 looks better, but the path of length 6 stands beside the longest edge, and it wins. Paths that stand at different vertices must both be kept.

### A set as a number

The code stores a set as a number called a bitmask. Bit `i` is 1 when vertex `i` has been visited. The set {0, 1, 3} is `1011` in binary, which is 11. The bit for vertex 0 is on the right.

- `(mask >> u) & 1` asks whether `u` is visited.
- `mask | (1 << u)` adds `u` to the set.

Adding a vertex makes the number larger. So when the loop reaches a set, every path into it has been tried, and its row is final.

Solving each small set once and building on it is called dynamic programming over subsets.

### Traps

- **Reading only the row with every vertex.** A path may stop anywhere, and some graphs have no path through all the vertices. On `long-spur` that gives false, but the answer is true.
- **Counting a tie.** The path must be longer than `k`. On `single-edge-tie` the only edge equals `k`, so the answer is false.
- **Stepping on a visited vertex.** On `triangle-tie` that makes a longer walk that isn't a path, and returns true instead of false.

### Cost

There are `2^n` sets and `n` places to stand. Each pair tries up to `n` next vertices. That is O(2^n × n²) time and O(2^n × n) space. With ten vertices, all joined, the loop extends a path 9,225 times. Trying every path took almost a million steps.
