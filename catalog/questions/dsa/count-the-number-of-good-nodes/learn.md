## Pattern

Work out a value for every node of a tree from its children's values, finishing each child before its parent.

## Key insight

A branch holds its top node plus its own child branches. So a node's size is 1 plus its children's sizes, and no branch has to be walked twice.

## Questions that lead there

1. Show `question`. Which nodes hang under node 0, and how many nodes does each child branch hold? Is node 0 good?
2. Is a node with no children good? What about a node with one child?
3. The links have no direction. How can we find out which neighbour of a node is its parent?
4. How would you judge one node, straight from the definition? Show `every-branch`, then step through it.
5. Look down column 6 of the grid. Why was node 6 walked three times? How bad does that get on a long chain?
6. Say you already know the sizes of a node's child branches. How do you get the size of the node's own branch?
7. So which nodes must be finished before a node's turn? The first walk reached every parent before its children. How can we use its list?
8. Show `add-up`, then step through it. Before each step, ask for the parent's new size.
9. With all the sizes known, what do you read to judge a node? Show `compare`, and stop after the root. Its first two branches match, so why isn't it good?

## Traps

- **Comparing only the first two branches.** Ask: "What if there is a third child?" Let them run `three-branches-trap`.
- **Counting the parent as one of the children.** Ask which neighbours lie below the node. Let them run `path-of-four`.
- **Calling a node with no children bad.** Ask which two branches differ. Let them run `two-nodes`.
- **Comparing how many children each child has, not how many nodes.** Let them run `unequal-chains`.
- **Taking the first end of each link as the parent.** Let them run `shuffled-edges`.
- **Recursing down a long chain.** Ask how many calls are open at the deepest node. Let them run `straight-path`.

## Prerequisites

- Storing a tree as a list of neighbours for each node.
- Walking a tree from its root with a stack or with recursion.
