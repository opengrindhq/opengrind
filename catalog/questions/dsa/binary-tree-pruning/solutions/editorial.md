## Check each subtree for a 1

A node that holds `0` doesn't tell you whether it goes. A `1` may sit far below it, and then it must stay.

The simplest way is to go and look. At each node, search its whole subtree for a `1`, and stop at the first one found. If there is none, the node goes, and everything under it goes too. If there is one, the node stays, and its two children get the same check.

The picture below runs this on the fourth example. Watch the blue nodes: they are the ones each search looks at.

<figure data-figure="search-each"></figure>

This is correct, because every node that stays has been checked against the rule itself. But the searches overlap. The search from the root looked at the whole left side. The next search looked at the same three nodes again.

A deep node can be searched once for every node above it. In a chain with its only `1` at the bottom, the first search looks at every node, the next at one fewer, and so on. That is O(n²) time in the worst case. The space is O(n), for the nodes a search has seen and the calls still open. With at most 200 nodes it is fast enough, so it is a fine first answer.

## Prune the children first, then decide on the node

The search from a node asks something its children could have answered already. So settle both children first. A child that is still there has a `1` in its subtree. A child that was removed has none.

That leaves one check at each node. It stays if its value is `1`, or if a child is still there. Otherwise it goes.

In code, a call on a node returns the node if it stays, and nothing if it goes. The parent stores what comes back as its new child, and that is what cuts the link. The picture below runs this on the same tree. Watch the root's left child: its own children go first, and only then is it clear that it must go too.

<figure data-figure="settle"></figure>

Visiting both children before their parent is called a post-order walk.

### Why it is correct

Start at the leaves. A leaf has nothing below it, so its own value decides, and that decision is right. Every other node decides from children that are already settled correctly. So its decision is right too, all the way up to the root. If the root goes, its call returns nothing, which is the empty tree.

### Two near-misses

One shortcut is to remove only the leaves that hold `0` in the tree you were given. The picture below runs it on `[1, 0, null, 0]`. A node can become a childless `0` only after its child has gone, and this version never looks at it again.

<figure data-figure="first-leaves"></figure>

The other is to remove every `0` with its whole subtree. On `[0, null, 1]` that removes the root and the `1` below it, but the answer is the whole tree.

### Cost

Each node is settled once, with a constant amount of work, so the time is O(n). The space is O(h), where h is the height of the tree, for the calls still open. In a chain, that is n.
