## Walk from every start

A walk has to end, but you can't tell from its first node how long it will be. It may run down a long line of nodes first, and then go round a loop.

So follow it. From each starting node, take the arrows one at a time and keep a set of the nodes seen. Stop at the first node already in the set. The size of the set is the score.

The picture below does this on six nodes. Each step walks from one start. It fills one row of the grid, a cell for each node visited.

<figure data-figure="every-start"></figure>

Every score is right, because every walk is really followed. But look at the grid. Six nodes took 23 visits. Nodes 2, 4 and 5 are visited again in every row.

One walk can pass all `n` nodes, so this is O(n²) time in the worst case. A line of 100,000 nodes would take about 5 billion visits. The set holds at most `n` nodes, so it is O(n) space.

## Find the loops, then fill in the rest

Two walks that meet at a node are the same from there on, because that node has only one arrow out. So a part that has been walked once never needs a second walk.

Start at a node with no score and write down the nodes as you pass them. Stop when the arrow leads to a node you know. There are two ways that can happen, and the picture below shows both. Watch the row under the nodes.

<figure data-figure="walk-once"></figure>

**The node is on this walk.** Then the walk has closed a loop. The loop runs from that node to the end of the row. A walk from any node of the loop goes round it once, so they all score the loop's length.

**The node was scored by an earlier walk.** Then there is no new loop, and nothing beyond that node needs walking.

Either way, some nodes at the front of the walk have no score yet. Each is off the loop, so no walk ever comes back to it. Its own walk is itself, plus the whole walk of the next node. So its score is the next node's score plus one.

The next node has to be scored first. That is why we go back along the walk, from its end to its start.

<figure data-figure="fill-in"></figure>

Saving an answer and reusing it like this is called memoization. Finding the loop by meeting a node of the current walk is cycle detection.

### Two near misses

Both stops look alike: the arrow leads to a node already visited. They must be told apart. That is why the code keeps three states for a node: not seen, on the current walk, and finished. Without them, `edges = [1, 0]` looks like a walk into a finished node whose score is still 0.

The other trap is to score every start with the loop's length alone. On `edges = [1, 2, 1]`, node 0 is not on the loop. Its walk visits 0, 1 and 2, so it scores 3, not 2.

### Cost

The picture below puts the same run on the first approach's grid. Six visits are left of the 23.

<figure data-figure="each-once"></figure>

Each node joins one walk, once, and is scored once. That makes O(n) time. The scores, the states and the walk each hold at most `n` values, so it is O(n) space.

Write the fill as a loop, not as recursion. One walk can be 100,000 nodes long, and that many nested calls can overflow the call stack.
