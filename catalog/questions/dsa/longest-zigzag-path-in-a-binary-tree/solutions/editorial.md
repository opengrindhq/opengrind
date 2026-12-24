## Walk a zigzag from every node

The longest zigzag can start anywhere in the tree, and nothing at the root says where.

But once we pick a start and a first side, the path is forced. A left step must be followed by a right step, then a left one, until the next side has no child. So each node starts just two walks: one with a first step left, one with a first step right.

The simplest way is to take both walks from every node and keep the longest. The picture below does this on the fourth example. Watch the line from 60 to 70 in the first four steps.

<figure data-figure="walks"></figure>

This is correct, because every start and both first sides are tried. But that lowest line was walked three times, from 30, from 50 and from 60.

It is worst when the tree is one long chain that zigzags all the way down. Then every start walks to the bottom. A chain of 50,000 nodes takes about 1.25 billion steps. The time is O(n × h), where h is the height of the tree. The space is O(h), for the nodes waiting to be a start.

## Keep two lengths for each node, from the bottom up

Take a path that starts with a step right. What comes after that step? The next step must go left. So the rest of the path is itself a zigzag, one that starts at the child with a left step.

The picture below shows this for two starts. Look at the root in the second one: its child 30 has a longer zigzag that the root can't use.

<figure data-figure="rest-of-path"></figure>

So one number per node is not enough. Each node needs two: its longest zigzag with a first step left, and its longest with a first step right.

- **First left:** 1 plus the left child's first-right number.
- **First right:** 1 plus the right child's first-left number.

A missing child means no step, so that number is 0.

These sums read the children's numbers, so the children must be done before their parent. The code lists the nodes with every parent before its children, then goes through that list backwards.

The picture below fills in both numbers for the same tree. Watch each sum cross over to the other row of the grid.

<figure data-figure="two-lengths"></figure>

The answer is the largest number in the grid, 3. It belongs to node 30, not to the root, so we keep the best as we go.

Building each answer from saved answers to smaller parts is called dynamic programming. Here the parts are the subtrees.

### Why nothing is missed

Every zigzag with at least one step starts by going left or right from some node. After that step, the best way to go on is the child's longest zigzag towards the other side. That is exactly the number we add. So both numbers are right at every node, and the best covers every possible start.

### The usual mistake

It is tempting to keep only the larger number at each node. Then a parent may add a zigzag that goes on to the same side. On `root = [1, 2, null, 3, null, 4]`, three left steps in a row, that code returns 3. The answer is 1.

### Cost

Each node is handled once, with a few lookups, so the time is O(n). The space is O(n), for the list of nodes and two numbers for each.

A recursive version works too. But in a chain of 50,000 nodes it would go 50,000 calls deep, which can overflow the call stack. Going through a list avoids that.
