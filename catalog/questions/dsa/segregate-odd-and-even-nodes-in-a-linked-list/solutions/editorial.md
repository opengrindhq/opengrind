## Collect the nodes, then link them

Telling odd from even is easy. The hard part is moving nodes between groups while their links still hold the old list together.

The plain way uses extra memory. Walk the list once, and put each node into one of two arrays: odd or even. Then place the even array after the odd one, and link each node to the next.

<figure data-figure="relink"></figure>

The last node must link to null, which means no next node. Otherwise its old link leads back into the list.

This takes O(n) time. But the arrays hold an entry for every node, so they cost O(n) extra space. The nodes can already hold on to each other through their links.

## Relink during the walk

A node's group depends only on its own value. So we can place each node the moment we meet it, and never move it again.

Keep two chains, one for the odd nodes and one for the even ones. A chain is a linked list we are still building. For each, remember two nodes:

- The **head** is where the chain starts.
- The **tail** is its last node, where the next one is added. Adding takes one link and no walk.

Watch each new node land behind the ones that came before it.

<figure data-figure="split"></figure>

### The two links at the end

After the walk, two links are left to write. The even chain must end, so its tail links to null. Then the odd tail links to the even head.

The next picture shows the same run as arrows. A grey arrow is an old link that hasn't been rewritten yet.

<figure data-figure="links"></figure>

A pass rewrites only the link out of a tail, and the walk has already passed that node. So the nodes still to visit are never lost.

Leave out the link to null, and 5 leads to 4, 4 to 2, 2 to 9, and 9 back to 5. Anyone reading the list goes round forever. The test `two-nodes-even-first`, which is 2, 1, catches it with only two nodes.

### When a chain is empty

With no odd nodes, there is no odd tail to link from. The answer is the even chain. With no even nodes, there is no even tail to end, and the odd tail links to null. An empty list gives back null.

You can also start each chain with a spare node, called a dummy head. Then every chain has a tail, and these checks go away.

### Why it is correct

Every node joins exactly one chain, so none is lost or doubled. Nodes join in list order and always at the tail, so each group keeps its order. The join puts every odd value before every even one.

### Three traps

**Adding at the front.** It needs no tail, so it looks simpler. But each new node lands before the older ones.

<figure data-figure="front"></figure>

**Splitting by place.** Sending the first, third and fifth nodes to the front ignores their values. On 2, 1 it leaves the list as it is, but the answer is 1, 2.

**Testing for a remainder of 1.** In C++, Java and JavaScript, -3 % 2 is -1. So `== 1` sends -3 to the even chain, and the second example comes out wrong. Test `!= 0` instead.

### Cost

Each node is looked at once and linked once, so the time is O(n), the same as before. The saving is memory: two heads, two tails and two walking pointers take O(1) extra space.
