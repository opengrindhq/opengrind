## Trip counts, then two totals per node

One halved node can make many trips cheaper. But it also stops all its neighbours from being halved. So we have to weigh what a node saves against what it blocks.

The simplest way is to try every set of nodes, skip the sets with two neighbours, and add up all the trips. It is correct, but every node doubles the number of sets. With 50 nodes that is about 10¹⁵ sets.

### Give each node one cost

The trips look like the hard part, but they can go first. If 2 trips pass through a node of price 10, that node adds 20 to the total. Halve it, and it adds 10. Nothing else about the trips matters.

A tree has only one path between two nodes. To find it, search outward from `start` and note, for each node, the node we came from. Then follow those notes back from `end`, adding one trip to each node on the way. The picture below does this for the fourth example.

<figure data-figure="count-trips"></figure>

Now the trips are gone. Each node has a cost, and halving it saves half of that cost.

### The costliest node is a trap

It is tempting to halve the costliest node first, then the next one that is still allowed. The picture below tries it on three nodes in a line, where two trips go from one end to the other.

<figure data-figure="busiest-first"></figure>

Halving node 1 saves 12, more than any other node. But it blocks both ends, which save 10 each. We can't judge a node without knowing what happens around it.

### Two totals per node

Hang the tree from node 0. Now take any node and everything below it. The rest of the tree affects this part in one way only: if the parent is halved, this node can't be.

So each node needs two totals for its part of the tree:

- `full`: the least total when this node pays full price. Each child is free to do either, so add the smaller of the child's two totals.
- `halved`: the least total when this node is halved. Each child must pay full price, so add the child's `full`.

The picture below goes back to the fourth example. Watch node 1. On its own part of the tree, halving it looks better: 26 against 28. Then see which of the two numbers the final answer uses.

<figure data-figure="two-totals"></figure>

The answer is 38, and it uses node 1's 28. Halving node 0 needs node 1 at full price. If we had kept only the smaller number, 26, that choice would be lost.

Building the best totals of small parts into larger ones is dynamic programming. On a tree it is often called tree DP.

A child must be finished before its parent. So the code first walks down from node 0 with a stack and lists every parent before its children. Reading that list backwards gives the order we need.

### Why it is correct

Parts below two different children share no nodes and no edges. Once we know whether their parent is halved, they can't affect each other, so their best totals simply add up. Every allowed choice either halves the top node or doesn't, and we work out the best of both.

Three slips are easy to make:

- **Settling too early.** If each node takes its smaller total for good, `example-4` returns 45 instead of 38.
- **Forgetting the rule between a node and its child.** If a halved node also adds the child's smaller total, `example-1` returns 11 instead of 15.
- **Missing an end of the trip.** Both ends pay. If the walk back stops before `start`, `example-1` returns 8 instead of 15.

### Cost

Each trip searches the tree once, which takes O(n) time. So all the trips take O(trips × n). The pass from the leaves up looks at each edge twice, which is only O(n) more. The neighbour lists, the counts and the totals take O(n) space.
