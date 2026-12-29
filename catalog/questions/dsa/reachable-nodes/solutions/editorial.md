## Search from every node

Following arrows from one node is easy. Counting is where it goes wrong: two paths can meet at the same node, and a cycle leads back to nodes you already have. Each node must be counted once.

### Count from one start

Keep a mark on every node found so far. Mark the start first, because it reaches itself. Then follow arrows. An arrow to an unmarked node finds something new, so mark it. An arrow to a marked node is ignored.

Found nodes wait in a queue, a line where the first in is the first out. Take one, count it, and follow its arrows. When the queue is empty, no arrow leads anywhere new, and the count is final.

The picture below runs this on the fourth example, for each start in turn. In the first search, watch node 2. Node 1 finds it, and then node 3 has an arrow to it as well.

<figure data-figure="count-once"></figure>

This is breadth-first search. The order doesn't matter here, only what gets marked. A stack in place of the queue gives the same counts.

**Mark a node when it joins the queue, not when it leaves.** In between, a second arrow could find it unmarked and add it again. With edges 0 to 1, 0 to 1 again, 0 to 2 and 1 to 2, node 0 would count node 1 twice.

### Start again with clean marks

Each node asks its own question, so each search needs its own marks. Below, every step is one whole search and fills one row. Node 0 reaches all four nodes, but nodes 1 and 2 reach only each other and themselves.

<figure data-figure="each-start"></figure>

Clearing the marks is easy to forget. The next picture keeps them. After the first search every node is marked, so the later starts are skipped.

<figure data-figure="stale-marks"></figure>

### Why it's correct

Every marked node was found by an arrow from another marked node, so there is a real path to it from the start. Nothing extra is counted.

Nothing is missed either. Take any path from the start. Its first node is marked, and every marked node has its arrows followed. So the next node on the path gets marked too, and so on to the end.

### Why not add up the neighbours' counts?

It is tempting to say that a node's count is 1 plus the counts of the nodes its arrows lead to. In the example, node 0 has arrows to node 1, which reaches 2, and node 3, which reaches 3. That gives 1 + 2 + 3 = 6, but there are only 4 nodes. Nodes 1 and 2 were counted on both sides.

Cycles break it too: nodes 1 and 2 would each need the other's count first. A count alone doesn't say which nodes it covers, so we search again.

### Cost

One search takes each node at most once and looks at each edge at most once. Clearing the marks takes `n` steps. With `m` edges, that is O(n + m) for each start and O(n × (n + m)) time for all of them. At 1,000 nodes and 1,000 edges, that is about 2 million steps.

The stored edges take O(n + m) space. The marks and the queue add O(n), and only one search uses them at a time.
