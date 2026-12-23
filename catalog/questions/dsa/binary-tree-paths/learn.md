## Pattern

Backtracking on a tree: add a value going down, save at a leaf, remove the value coming back up.

## Key insight

A child's path is its parent's path plus one value. If each node removes the value it added once everything below it is finished, one shared list always holds the way from the root to the current node.

## Questions that lead there

1. Show `question`. Where does a path end? Does one end at the node 2?
2. When you stand at a leaf, can you see the nodes above it? So what must you bring along?
3. How could a node give its children what they need? Show `carry`, then step through it.
4. In that picture, why can't the left branch spoil the path to 9?
5. In a chain of 100 nodes, how much does the last node write? And all of them together?
6. What if all nodes shared one list, and each added only its own value? Show `never-remove`, then step through it.
7. Which values in the second path don't belong, and when should they have gone?
8. So what must a node do when everything below it is finished? Show `shared-list`, then step through it.
9. After a whole branch is finished, what does the list hold, compared with before we went in?

## Traps

- **Treating a node with one child as a leaf.** Ask: "Is there still a node below it?" Let them run `single-child-middle`.
- **Never removing a value.** Ask: "What does the list hold after the left leaf?" Let them run `fork-at-root`.
- **Saving the list itself.** Ask what the list holds when the walk is over. Join it into a new string at the leaf.
- **Removing only at leaves.** In the shared-list picture, ask who removes 2. Every node removes its own value.

## Prerequisites

- What a binary tree is: root, child, leaf.
- Recursion on a tree: visit the children, then return.
- Joining a list of strings with a separator.
