## Pattern

Dynamic programming on a tree: settle the children first, and keep two numbers for each node, one for each first step.

## Key insight

After a step right, the next step must go left. So a path that starts right is one step plus the right child's longest zigzag that starts left. The other side mirrors this. A missing child means no step, so that number is 0.

## Questions that lead there

1. Show `question`. After a first step right, which side must the second step take?
2. Once you pick a start and a first side, is there anything left to choose?
3. How would you find the longest path with no cleverness at all? Show `walks`, then step through it.
4. How many times was the line from 60 to 70 walked? What would happen in a long chain that zigzags all the way?
5. Take one step right from a node. What kind of path is the rest? Show `rest-of-path`, the first tree only.
6. Now start at the root and step right to 30. Which of the paths from 30 can you use? Show the second tree.
7. So how many numbers does a parent need to know about each child?
8. What are the two sums for one node? What if a child is missing?
9. Which nodes must be done first? Show `two-lengths`, then step through it.
10. Why isn't the answer always one of the root's two numbers?

## Traps

- **Starting at the root only.** Ask where the longest path in the picture begins. Let them run `off-root-zigzag`.
- **Counting only paths that start left.** Ask what happens when the first step goes right. Let them run `right-first`.
- **Keeping only the larger number at each node.** Ask whether two left steps in a row are allowed. Let them run `straight-left-chain`.
- **Counting a missing child as a step.** Ask how many steps a single node can take. Let them run `single-node`.

## Prerequisites

- Walking a binary tree so that children are handled before their parent.
- Storing a value for each node in a map.
