## Merge groups with sizes

An edge names only its own two nodes. A group's size depends on edges far apart in the list, and one late edge can turn two groups into one.

A simple way is to give every node a label. When an edge links two labels, rename every node that carries the second one. At the end, count the nodes under each label. It is right, but each merge may look at every node. With up to 100,001 nodes in one group, that is about 10 billion looks.

### One link moves a whole group

The renaming is the slow part, so let one node speak for each group. Give every node a parent. A node that is its own parent is a **root**, and it stands for its group. To find a node's group, follow parents up to the root.

Now a merge is one change: put one root under the other. Every node below it comes along. Only the root needs the group's size, so the kept root adds the size of the one that moved.

For each edge, climb from both ends:

- **Two different roots** mean two groups. Put the smaller one under the larger and add the sizes.
- **One root** means the two nodes are already together. Nothing changes. A repeated edge, an edge that closes a ring and an edge from a node to itself all land here.

The picture below reads the fourth example, one edge at a time. Watch the size row: it changes only when two roots meet.

<figure data-figure="merge"></figure>

This is called **union-find**, or disjoint set union. The nodes can be any numbers up to a billion, so parents and sizes live in maps. A node enters the maps when an edge first names it.

### Read the sizes at the end

After the last edge, each root holds its group's size. Two kinds of node must be passed over:

- **A node that is not a root.** Its size stopped being updated when it went under another root.
- **A root with size 1.** Its only edges go back to itself, and the question ignores it.

The picture below checks every node of the same example.

<figure data-figure="read-sizes"></figure>

Node 2 shows the first case. It still holds size 2, from before its group merged. A solution that reads every size returns `[2, 4]` here, but the answer is `[3, 4]`. Node 7 shows the second. Counting it would make the smallest 1.

### Why it's correct

Two nodes share a root exactly when some path of edges links them, because only an edge ever joins two groups. Every node starts with size 1, and each merge adds two groups with no node in common. So a root's size counts each of its nodes once. At the end the roots are the components.

The check for equal roots matters. Without it, the edges `[[1, 2], [1, 2], [2, 1]]` add a group to itself. The group has two nodes, but its size comes out as 8.

### Cost

With `E` edges there are at most `2E` nodes. Two habits keep the climbs short: the smaller group goes under the larger, and each climb points nodes at their grandparents on the way. Together they make a climb take a nearly constant number of steps on average, written `α(E)`. That number is at most 4 for any input that fits in a computer.

So the time is O(E α(E)), when a map lookup takes constant time. The C++ code uses a sorted map, which adds a factor of log E. The two maps take O(E) space.
