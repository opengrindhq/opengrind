## Try every node as the root

Pick another root and parents can change all over the tree. So how do we know which guesses are correct for each one?

The simplest way is to try them all. Make one node the root and walk outward from it. Whoever finds a node first is its parent. Then a guess `[u, v]` is correct exactly when `v`'s parent is `u`. Count those, and compare the count with `k`.

The picture below does this on the fourth example, the tree with six nodes. Watch the table of parents fill, one row for each root.

<figure data-figure="every-root"></figure>

It is correct, because every root gets its own full check. But each root costs a walk over all `n` nodes and a look at all `g` guesses. That is O(n × (n + g)) time and O(n) extra space. With 100,000 nodes and 100,000 guesses, it is about 20 billion steps.

Now compare two rows of the table whose roots are joined, such as 0 and 1. They are almost the same.

## Move the root over one edge

Moving the root to a neighbor turns only one edge round: the edge between the two. For every other edge, both roots are on the same side, so its nearer end stays the parent.

The picture below moves the root from node 0 to node 1. Watch which arrow turns.

<figure data-figure="one-edge"></figure>

Say the root moves from `p` to `v`. At most two guesses are about this edge:

- **`p → v` was correct and no longer is.** If it was guessed, the count loses 1.
- **`v → p` was wrong and is now correct.** If it was guessed, the count gains 1.

So `correct[v] = correct[p] − lost + gained`, where `lost` and `gained` are each 0 or 1. Put the guesses in a hash set, a collection that can tell at once if it holds a pair. Then each move takes constant time.

We need one count to start from. Walk the tree once from node 0, and count its correct guesses in full. Then visit the other nodes with every parent before its children, so the parent's count is always ready.

The picture below runs this on the same example. Watch the two rows that could change at each edge: some moves lose a guess, some gain one, and some do neither or both.

<figure data-figure="walk"></figure>

Carrying an answer from one root to the next like this is called rerooting.

### Why it's correct

Node 0's count is right, because we counted it directly. Each move changes the count by exactly the guesses that change. So if a parent's count is right, its child's is too, and every node is reached this way.

Losing guesses is easy to remember, and gaining them is easy to forget. Test `reversed-guess` has two nodes and the single guess `1 → 0`, with `k = 1`. Without the gain, both counts stay 0 and the answer comes out as 0. It should be 1, because root 1 makes the guess correct.

The walk uses a list, not recursion. Test `large-path-tree` is one line of 100,000 nodes, and a recursive walk could go that deep and run out of stack.

### Cost

The walk, the first count and the moves each touch a node or a guess a constant number of times. So the time is O(n + g). The neighbor lists and counts take O(n) space and the set of guesses takes O(g), so the space is O(n + g).
