## Try every order of first visits

A walk can start anywhere, turn back and pass through a node twice. So there is no obvious next move to pick.

One thing is fixed. Every full walk meets the nodes for the first time in some order. Between two first visits, it crosses at least the shortest distance between those two nodes. We can always follow that shortest path, so an order costs the sum of its legs.

First find the shortest distance between every two nodes. The code does this with Floyd-Warshall, which tries each node as a stop on the way. Then add up every order and keep the smallest total. The picture below does this for a graph of three nodes.

<figure data-figure="every-order"></figure>

It is correct, because the best walk has an order too. But `n` nodes have `n!` orders, and each takes `n` steps to add up. That is O(n! × n) time and O(n²) space. Twelve nodes have about 479 million orders.

## Search over (node, nodes touched) states

Many of those orders repeat work. Suppose two walks stand on the same node and have touched the same nodes. **Whatever finishes one of them finishes the other, so only the shorter one matters.** How each got there makes no difference.

So describe a walk by two things: the node it is at, and the set of nodes it has touched. That pair is its state. Crossing an edge moves to another state and always costs 1. The question is now a plain one: what is the fewest edges from a starting state to any state with every node touched?

Breadth-first search answers that. It keeps a queue, a line where new states join at the back and leave from the front. States then leave in order of the edges crossed. The picture below runs it on the same three nodes. Watch for the states that are skipped.

<figure data-figure="one-state"></figure>

Eight states were taken instead of six orders, so nothing is saved yet. The saving comes as `n` grows: twelve nodes have at most 49,152 states.

### Why the set is part of the state

The third example has three outer nodes, and any shortest walk must return to node 0. The picture below lays out one such walk, state by state.

<figure data-figure="back-again"></figure>

A search that marks only the node would visit node 0 once and never again. With the set in the state, node 0 with more nodes touched is somewhere new.

The code stores a set as a number, called a bitmask. Bit `i` is 1 when node `i` has been touched. So `visited | (1 << nxt)` adds a node, and the set is full when the number is `2^n - 1`.

### Why it's correct

Every move between states is a real edge, and every walk is a path through states. Each edge costs 1, so breadth-first search first reaches each state with the fewest edges. The first full state taken from the queue is therefore a shortest walk. Every node is a starting state, so the best start is never left out.

### Traps

Two rules look harmless and break the search:

- Never stepping onto a touched node. On `star-four-trap` the queue runs empty and the code returns -1. The answer is 6.
- Starting only at node 0. On `centre-start-trap` that gives 3, because the walk must come back through the middle. Starting at an outer node gives 2.

### Cost

There are `n` nodes and `2^n` sets, so at most `n × 2^n` states. Each is taken at most once and looks at up to `n - 1` neighbours. That is O(n² × 2^n) time. The marks and the queue take O(n × 2^n) space.
