## Pattern

Turn a list of parents into lists of children in one pass, then link the nodes from those lists.

## Key insight

Each entry of the list says which children list its node belongs in. Reading the labels in increasing order fills each list smallest first, so the first child is the left one and nothing needs sorting.

## Questions that lead there

1. Show `question`. What does one entry of the list tell you? Which node is the root?
2. To build the tree, what must each node know that the list doesn't say directly?
3. How would you find the children of one node with no cleverness at all? Show `scan`, then step through it.
4. How many reads is that for 100,000 nodes? How many of them find a child?
5. When you read that node 3's parent is 0, what could you write down so you never have to look for it again?
6. Show `collect`, then step through it. Stop when node 1 is read. Why does it come after 0 in the list, and could it ever be the other way round?
7. Now you have the lists. Which child goes left, and which goes right? Show `attach`, then step through it.
8. Nodes 0 and 1 got their children before the root was reached. Why is that not a problem?
9. Could you skip the lists and just compare a child with its parent? Ask for a guess, then show `beside-parent` and step through it. What should a child be compared with?

## Traps

- **Comparing the child with its parent.** An only child with a larger label lands on the right. Ask: "Which side does a child take when it has no sibling?" Let them run `root-then-child`.
- **Taking node 0 as the root.** The root is the node whose entry is -1, wherever it is. Let them run `child-then-root`.
- **Larger child on the left.** This happens when the labels are read from the back, or when each new child is put in front. Let them run `example-1`.
- **Linking before the parent exists.** In a single pass that makes nodes as it goes, node 0 can name parent 2 before node 2 is made. Ask: "Which nodes exist when you read the first entry?" Let them run `example-2`.
- **A function that calls itself for each child.** Ask how deep the calls go on a chain of 100,000 nodes. Two plain loops have no such limit.

## Prerequisites

- Binary trees, with left and right children.
- A list of lists, and adding to the end of one.
