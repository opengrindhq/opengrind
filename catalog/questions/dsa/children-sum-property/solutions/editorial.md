## Check each parent against its children

The rule is easy to test at one node. What is hard is knowing which nodes have a rule to test, and that none was missed.

Call a node with at least one child a parent. Its value must equal the sum of its children's values. A node with no children is a leaf, and a leaf passes with any value.

The plain way is to do exactly that: visit every node, and test each parent. That is at most two additions and one comparison for each node. No faster method can skip a parent, because the one it skips could be the only one that breaks the rule. So the plain way is already the best one, and the work lies in getting it right.

One fact keeps it small. A parent's rule uses its own children and nothing deeper. There is no need to add up everything below a node, or to carry a sum up the tree.

To visit every node we use a queue, a line where the first one in is the first one out. It starts with the root. Taking a node from the front puts its children at the back. This visits the tree level by level, and is called a breadth-first walk.

The picture below runs it on the first example. Watch the 3: it is part of the root's sum, and then it has a sum of its own.

<figure data-figure="walk"></figure>

A tree can look fine at the top and break further down. The next picture runs the same walk on a chain of four nodes, where each parent has one child. A missing child adds zero.

<figure data-figure="deep-break"></figure>

### Why it's correct

Every node except the root enters the queue once, when its parent is taken. So every parent is checked, and each check is the rule itself. If one parent breaks the rule, the answer is false whatever the others do, so the walk can stop there. If the queue runs empty, every parent has passed, and the answer is true.

Three slips break it:

- **Checking only the root** trusts the parents below it. On `chain-false`, the chain above, it returns true. The answer is false.
- **Comparing with the left child only** forgets half the sum. On `right-carries`, `[5, 2, 3]`, it compares 5 with 2 and returns false. The answer is true, because 2 + 3 = 5.
- **Skipping a parent with one child** treats a missing child as no rule at all. On `single-child-fail`, `[10, 3]`, it returns true. The answer is false, because 3 + 0 is not 10.

The picture below shows the last slip on the same chain.

<figure data-figure="skipped"></figure>

Two cases need no extra code. A tree of one node is a leaf, so the answer is true. Values can be negative, so a sum can be smaller than either child, and the check stays the same.

### Cost

Each node is taken from the queue once, with a constant amount of work. So the time is O(n) for `n` nodes.

The queue can hold a whole level of the tree, and the widest level can have about half the nodes. So the space is O(n).
