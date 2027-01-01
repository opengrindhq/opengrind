## Walk up from Y

Each node knows its parent, but not what hangs below it. So looking down from `x` is awkward. Looking up from `y` is easy.

Start at `y` and follow parent links. If the climb meets `x`, then `x` is an ancestor of `y`. If it passes the root first, it isn't. The climb checks `y` itself before it moves, because a node is its own ancestor.

The picture below answers the four pairs of the first example. Watch the second and third pairs: both climb from node 5, and nothing is kept from one climb to the next.

<figure data-figure="climb"></figure>

One climb can visit every node on the way to the root. In a tree that is one long chain, that can be all `n` of them. With `q` pairs, this takes O(n × q) time in the worst case. For 100,000 nodes and 100,000 pairs, that is up to 10 billion steps. Apart from the answers it returns, it needs only O(1) space.

## Entry and exit times

We want to answer a pair without moving through the tree at all. So let's do one walk first, and write down what every pair needs.

Walk the tree from the root, and finish one branch before starting the next. This is a depth-first search. Give each node the next number when we enter it: 0, 1, 2 and so on. That number is its entry time.

Between entering `x` and leaving it, the walk enters only nodes below `x`. So `x` and everything below it get numbers side by side, with no other node between. That unbroken run of numbers is the span of `x`. When we leave `x`, the next unused number marks where its span ends. We store it as the exit time.

Watch the grid below. A row stays orange while its node is open. It turns green when we leave the node and its span is known.

<figure data-figure="spans"></figure>

Now a pair needs no climb. Node `x` is an ancestor of `y` exactly when the entry time of `y` is inside the span of `x`:

`tin[x] <= tin[y] < tout[x]`

The next picture answers the same four pairs this way.

<figure data-figure="ask"></figure>

### Why it's correct

If `y` is `x` itself or is below it, we enter `y` no earlier than `x` and before we leave `x`. So its number is inside the span.

If `y` is anywhere else, we enter it before `x` or after we have left `x`. Either way its number is outside the span. The order in which a node's children are visited changes the numbers, but not this argument.

### Two ways to get it wrong

It is tempting to keep only entry times and check `tin[x] <= tin[y]`. That says who was entered first, not who is below whom. The picture below shows it fail on two nodes that are both children of the root.

<figure data-figure="start-only"></figure>

The second check must be a strict `<`. The exit time is the first number not in the span, so it may belong to a node in the next branch. On the same small tree, node 2 has exit time 3, and 3 is the entry time of node 1.

One more trap is in the code, not the idea. A recursive walk goes 100,000 calls deep on a long chain and can crash. The solution keeps its own stack instead. Each node goes on it twice: once to be entered, and once to be left after everything below it.

### Cost

Building the lists of children takes O(n) time. The walk enters and leaves each node once, which is O(n) more. Each pair is then two comparisons, so the total is O(n + q) time. The child lists, the two times per node and the stack take O(n) space.
