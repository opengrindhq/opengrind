## Two chains in one pass

Deciding a node's group is easy: compare its value with `x`. The hard part is moving nodes between groups while their links still hold the old list together.

### Start with copies

The plain way walks the list and copies each value into one of two arrays: below `x`, or `x` and more. Then it builds a new list from the first array, followed by the second.

That takes one pass and gives the right order. But it stores every value again and makes a new node for each, so it needs O(n) extra space. The nodes we need already exist. Only their links are wrong.

### Two chains instead of two arrays

Whether a node goes in front depends only on its own value. So we can place each node the moment we meet it, and never move it again.

Keep two chains, both empty at first:

- The **small chain** takes the nodes below `x`.
- The **large chain** takes the nodes with `x` or more.

For each chain, remember its head and its tail. The head says where the chain starts. The tail says where the next node goes, so adding one takes a single link and no walk.

The picture below runs this on 5, 9, 2, 8, 6, 1 with `x = 6`. Watch each new node land behind the ones that came before it.

<figure data-figure="split"></figure>

### The two links at the end

When the walk is over, the chains are separate and two links are left to write.

First, the large chain must end. Its last node still has the link it had in the original list. Here that node is 6, and it still points at 1, which is now in the small chain.

Then the small chain's tail links to the large chain's head.

The next picture shows the same run as arrows. Watch the grey ones: each is an old link that hasn't been rewritten yet. A pass only rewrites the link out of a chain's tail, which the walk has already passed. So the nodes still to visit are never lost.

<figure data-figure="links"></figure>

Skip the first of those two links, and 1 leads to 9, 9 to 8, 8 to 6, and 6 back to 1. Anyone reading the list goes round forever. The hidden test `two-nodes-swap` catches it with only two nodes, 8 and 3.

If the small chain is empty, there is no tail to link from. The answer is then just the large chain. If the large chain is empty, the small chain is the whole list, and an empty list gives back nothing.

Some people start each chain with a spare node, called a dummy head. Then a chain always has a tail, and these checks go away.

### Why it is correct

Every node joins exactly one chain, so none is lost or doubled. Nodes join in list order and always at the tail, so an earlier node stays in front of a later one. The join puts every value below `x` before the rest.

### Two traps

**A value equal to `x` is not small.** Only values below `x` go in front. On 4, 1, 4 with `x = 4`, testing `<=` leaves the list as 4, 1, 4. The answer is 1, 4, 4.

**Adding at the front turns a group around.** It needs no tail, so it looks simpler. But each new node lands before the older ones. On 5, 9, 2, 8, 1, 6 with `x = 6`, the small group comes out as 1, 2, 5, not 5, 2, 1.

### Cost

Each node is looked at once and linked once, so the time is O(n). Two heads, two tails and the walking pointers are all it keeps, so the extra space is O(1).
