You are given the root of a binary tree. Each node holds an integer, and values may repeat.

<figure data-figure="question"></figure>

A subtree is a node together with everything below it. Two subtrees are the same when they have the same shape and hold the same value in each place. A left child is never the same as a right child.

Some subtrees occur more than once in the tree. Return one root for each different subtree that does, however many times it occurs. A repeated subtree inside a larger repeated subtree counts too.

Any copy's root is accepted, and the roots may come in any order. If no subtree repeats, return an empty list.

Trees are written in level order: top to bottom, left to right, with `null` for a missing child.

## Constraints

- `1 <= number of nodes <= 5000`
- `-200 <= Node.val <= 200`
