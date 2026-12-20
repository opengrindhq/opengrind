## Check every subtree against its root

Whether a node is in the right place depends on every node above it, not only on its parent.

The first idea most people try misses that. It compares each node with its own two children: the left child must be smaller, the right child larger. The picture below runs it on the second example. Watch the 5: every check passes, yet the tree is not valid.

<figure data-figure="parent-only"></figure>

The 5 is smaller than its parent 9, as a left child should be. But it also sits in the right side of 7, so it must be larger than 7. No step compares those two.

The direct check follows the rule word for word. For each node, gather every value in its left side and check the largest is smaller than the node. Then gather its right side and check the smallest is larger.

It is correct but slow, because a deep node is gathered again for every node above it. On a straight chain of `n` nodes that is about `n²/2` visits: O(n²) time in the worst case, and O(n) space for the values gathered.

## Pass each node the range it must fall in

Follow the path from the root down to a node. Each time it goes left at some node, everything below must be smaller than that node. Each time it goes right, everything below must be larger. Every turn adds a limit, and only the tightest one on each side matters.

So each node gets a range: above some `low` and below some `high`. The root may hold anything. A left child keeps its parent's `low` and takes the parent's value as its `high`. A right child keeps the `high` and takes the parent's value as its `low`.

The picture below runs this on the second example. A stack holds the nodes still to check, each with its range. Watch the range the 5 is handed: above 7, from the root, and below 9, from its parent.

<figure data-figure="ranges"></figure>

A node's range holds exactly the limits its ancestors set. So a value inside it is on the correct side of every ancestor, and checking every node checks the whole rule.

The root's range must start at true infinities, or at numbers wider than any value. Starting at the smallest 32-bit integer rejects a valid tree that holds it, as in `extreme-values-valid`.

Each node is checked once, so the time is O(n). The stack holds at most about one waiting node per level, so the space is O(h), where `h` is the tree's height.

## Walk in order, checking as you go

The same fact gives a second check. Every value in a node's left side is smaller, and every value in its right side is larger. So visiting the left side, then the node, then the right side meets a valid tree's values in increasing order. This is an in-order walk.

The other way holds too. If the walk's values strictly increase, each node comes after its whole left side and before its whole right side. So the check becomes: is each value larger than the one just before it?

The picture below walks the second example. Watch the row of values visited: 3, then 7, then 5, which is not larger than 7.

<figure data-figure="in-order"></figure>

Only the previous value is kept, and it starts below every value. The comparison must be strict. Letting a value equal the one before it pass accepts `equal-child`, a 5 with another 5 as its left child.

A stack keeps the nodes passed on the way down the left. Each goes on and comes off once, so the time is O(n). The stack holds one path from the root, so the space is O(h). On a straight chain, `h` is `n`.

That is the same cost as the range walk. This walk is the one to prefer because it keeps one number, `previous`, where the range walk keeps two with every stack entry, and its code is shorter.
