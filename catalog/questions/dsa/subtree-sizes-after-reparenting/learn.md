## Pattern

Depth-first walk of a tree that keeps what it needs about the current path, and undoes each change on the way out. Then one pass that adds sizes up, children first.

## Key insight

The nodes entered and not yet left are exactly the current node's ancestors. For each letter, only the deepest of them can be the closest match, so one cell for each letter is enough.

## Questions that lead there

1. Show `question`. Why does node 2 move, and why does node 3 go along with it?
2. Why does node 4 end under node 5, and not under node 2?
3. How would you find one node's new parent with no cleverness at all? Show `climb`, then step through it.
4. The nodes hang from their new parents. Which sizes does one node add to? Show `count-again`, then step through it.
5. How many additions is that on a path of 100,000 nodes?
6. Nodes 3 and 4 climb through the same ancestors. If you walk down the tree once, what could you remember for both?
7. Two nodes on the path have the same letter. Which one can a node further down still choose?
8. Show `one-walk`, and step to the point where the walk leaves node 4. What should cell b hold now? Then step on to node 1. What would go wrong if node 5 were still there?
9. Every new parent is known. Which nodes have a final size at once, and who can go next?
10. Where does a node's new parent stand in the order of the walk? Show `add-up`, then step through it.

## Traps

- **Adding along the original parents.** Ask: "Node 2 moved away. Who should still count it?" Let them run `trap-moved-sizes`, then show the old-parents picture.
- **Not putting the old value back.** Ask what the cells should describe when the walk goes to another branch. Let them run `example-1`.
- **Emptying the cell instead of putting the old value back.** Ask whether another node with that letter is still on the path. Let them run `short-zigzag`.
- **Moving nodes while others still climb.** Ask which tree the rule talks about. Let them run `example-4`.
- **Adding in number order.** Ask: "Does a parent always have the smaller number?" Let them run `reversed-labels`.
- **Climbing for every node.** Right, but too slow. Let them run `long-path`.
- **Recursion on a long path.** Ask how many calls are open at the bottom of a path of 100,000 nodes.

## Prerequisites

- Trees: root, parent, child, ancestor, subtree.
- Turning a list of parents into a list of children for each node.
- Depth-first search, with recursion or with a stack of your own.
