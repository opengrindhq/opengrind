## Start a run at every node

Call a path whose values go up by one at each step a run. The longest run can start anywhere in the tree, and nothing at the root tells us where.

So the simplest way is to try every node as the start. From there, go down only to a child that is exactly one more, and count the nodes. If both children fit, keep the longer way down.

The picture below does this on the fourth example. Orange is the start, and blue is where its run goes on. Watch how often the 4 is read.

<figure data-figure="every-start"></figure>

This is correct, because every start is tried. But the 4 was read three times: from 2, from 3, and as a start itself.

It is worst when the whole tree is one long run. Then each node is read again from every node above it. The time is O(n × h), where h is the height of the tree. In a single chain of 30,000 nodes that is about 450 million reads. The space is O(h), for the nodes waiting to be a start and the calls going down.

## Carry the run down the tree

The first way asks how far a run goes on below a node. Ask instead how long the run is that **ends** at a node.

That has only one possible answer, because a node has only one parent. If the node is one more than its parent, it continues the parent's run, so its number is the parent's number plus 1. If not, a new run starts at this node, and its number is 1.

So one number from the parent is enough. Walk down from the root and hand each child its number. Going down a tree one branch at a time like this is called depth-first search.

The picture below fills in the same tree. Watch what happens at the 2, and then at the 7.

<figure data-figure="hand-down"></figure>

The 7 is a good test of the rule. The tree holds 5, 6 and 7, but 6 and 7 are both children of 5. No path goes through both.

### Why nothing is missed

Every run ends at some node. The number at that node is the length of the longest run ending there: it goes up through each parent until the first break. So the largest number in the tree is the answer. It can be at any node, so we keep the best as we go.

### The usual mistake

At a break, it is easy to add nothing and forget to go back to 1. The picture below runs that version on the same tree.

<figure data-figure="old-length"></figure>

The node 2 is handed a length of 2, which belonged to the run 5, 6. Two nodes later the count says 4, but the longest run has 3 nodes.

### Cost

Each node is visited once, with one comparison for each child, so the time is O(n). The space is O(h), because the walk holds one call for each node on the way down.

In a chain of 30,000 nodes the walk is 30,000 calls deep, which can overflow the call stack in some languages. Keeping the waiting nodes and their numbers on a stack of your own avoids that. The rule stays the same.
