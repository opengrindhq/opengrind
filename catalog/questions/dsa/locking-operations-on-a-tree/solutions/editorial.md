## Walk up for ancestors, walk down for descendants

`lock` and `unlock` look at one node. `upgrade` is the hard one, because its answer depends on nodes far above and far below. And if it refuses, no lock may have changed.

### One owner per node

Keep a list called `owner`, with one place for each node. It holds the user who locked the node, or 0 when the node is free. Users are numbered from 1, so 0 can't be mistaken for a user.

Now `lock` checks that the owner is 0 and writes the user there. `unlock` checks that the owner is this same user and writes 0. Each touches one cell.

The picture below makes every call of the fourth example. Watch the three upgrades: one works, and two are refused for different reasons.

<figure data-figure="owners"></figure>

### The two walks of an upgrade

An upgrade first checks that its own node is free. That leaves two questions, and each one is a walk.

**Is anything above locked?** Each node has one parent, so there is one path to the root. Follow `parent` from node to node and stop at the first locked one.

**Is anything below locked?** The parent list only leads up. So the constructor also builds a list of children for each node. Start from the children of `num`, take one waiting node at a time, and add its own children to the ones waiting. Any order works, since every one of them gets its turn. Note each locked node on the way.

Those notes do two jobs. An empty list means the upgrade is refused. Otherwise it is exactly the list of nodes to unlock.

The picture below takes the same three upgrades node by node. Watch the three needs turn green or red, and the owners: they change only when all three are green.

<figure data-figure="up-then-down"></figure>

### Why it is correct

The climb visits every ancestor, unless it meets a locked one and refuses. The walk down visits every descendant, because each node visited adds all its children. So no lock that matters is missed.

The walk must not stop early. In the fourth example, node 3 is locked, node 5 below it is free, and node 6 below that is locked. The first upgrade has to unlock both 3 and 6.

It is easy to forget the climb, since the lock being taken over is below. The picture below runs that mistake on a chain of three nodes.

<figure data-figure="never-looks-up"></figure>

### Cost

Setting up takes O(n) time. `lock` and `unlock` take O(1). An upgrade looks at each other node at most once, so it takes O(n) time.

That is fast enough here. With 2000 calls on 2000 nodes, the upgrades look at about 4 million nodes at most.

The parents, the children, the owners and the waiting nodes each hold at most one entry per node, so the space is O(n). In a chain, the lowest node is 2000 levels down. A function that calls itself for each child would go that deep, and the list of waiting nodes avoids it.
