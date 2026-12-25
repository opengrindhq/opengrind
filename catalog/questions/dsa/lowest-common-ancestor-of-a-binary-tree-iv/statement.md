A binary tree holds one integer in each node. No two nodes share a value.

You get the root of the tree and a list of values. Each listed value names one node in the tree. Return the value of the lowest node that has every listed node beneath it. A node counts as beneath itself, so a listed node can be the answer.

The picture below shows the second example. The listed nodes have a double border.

<figure data-figure="question"></figure>

Trees are given level by level, with `null` standing for a missing child.

## Constraints

- The tree has between `1` and `10^4` nodes.
- Every value is an integer from `-10^9` to `10^9`, and all values in the tree are different.
- The list has at least one value. Every listed value appears in the tree, and no value is listed twice.
