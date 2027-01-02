## Pattern

Turn a list of parents into lists of children, then walk down from one node with a stack.

## Key insight

The input says who is above each node, but deleting goes from parent to child. Turn the links around once, and the walk visits only the nodes that must go.

## Questions that lead there

1. Show `question`. If node 4 is deleted, which nodes go with it? Why does node 1 go?
2. The input gives each node's parent. Using only that, how could you tell whether node 1 is below node 4?
3. Show `climb`, then step through it. When does a climb stop early, and when does it end at a root?
4. Which nodes were looked at on more than one climb? What would that cost on one long chain of 100,000 nodes?
5. Suppose you started at the target and went down. What would you need to know about each node?
6. How could you get every node's children from `parents` in one pass?
7. Show `group`, then step through it. What happens to nodes 3 and 6? Node 1 is read before its parent 5: is that a problem?
8. Show `walk`, then step through it. What goes on the stack when a node is removed?
9. Why are nodes 0, 2, 3 and 6 never touched?
10. How do you return the rest in increasing order without sorting?

## Traps

- **Removing only the direct children.** Ask: "Node 2 is gone now. What about the nodes below it?" Let them run `trap-grandchildren`.
- **One pass that deletes a node when its parent is already deleted.** Ask what happens when a child has a smaller number than its parent. Let them run `child-before-parent`.
- **Leaving the target in the answer.** Ask whether the climb checks the node it starts from. Let them run `example-2`.
- **Using -1 as an index.** In Python, `children[-1]` is the last node's list, so every root becomes a child of the last node. Let them run `deep-leaf`: the walk goes round in a circle and never ends.
- **Climbing from every node on a deep tree.** Ask how many looks one chain of 100,000 nodes takes. Let them run `long-chain`.
- **Recursion that goes too deep.** Ask how many calls are open at once on a long chain. Plain Python stops at about 1,000, though the tests here run with a higher limit.

## Prerequisites

- A tree given as a list of parents.
- A list of lists.
- A stack: the last one in is the first one out.
