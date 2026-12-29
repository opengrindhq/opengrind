## Pattern

One depth-first walk that keeps a small table about the current path, and undoes each change on the way back up.

## Key insight

Values go only up to 50. Of all the ancestors with one value, only the deepest can be the nearest answer. So one node for each value is enough, as long as the table always describes the current path.

## Questions that lead there

1. Show `question`. Which nodes may be the answer for one node, and which may not?
2. How would you find it with no cleverness at all? Show `climb`, then step through it.
3. What tree makes that slow, and how many tests would it take with 100,000 nodes?
4. How many different values can the ancestors hold?
5. Two ancestors hold the same value. Can one be coprime with the node and the other not? Show `one-per-value`, up to the same value twice.
6. Which of the two could be the answer? Now show the one to keep.
7. If you had the deepest node for each value, how would you find a node's answer?
8. What must change in those cells when you go down to a child? And when you come back up?
9. Show `one-walk`, then step through it. Stop when the walk leaves node 2 and ask what its cell should hold now.
10. What goes wrong if nothing is ever put back? Show `never-removed`.

## Traps

- **Never taking a node out of the table.** Ask: "The walk has left that branch. Is that node still above this one?" Let them run `trap-sibling-branch`.
- **Emptying the cell instead of restoring it.** Ask who held the cell before. Let them run `back-to-the-root`: node 5 loses the root.
- **Taking any coprime ancestor, not the deepest.** The first one found by value may be far up. Let them run `two-branches`.
- **Writing the node in before looking.** A 1 is coprime with itself. Let them run `all-ones`.
- **Reading each edge as parent then child.** Edges come in either order. Let them run `reversed-labels`.

## Prerequisites

- Walking a tree depth-first, with your own stack.
- The greatest common divisor of two numbers.
- Turning a list of edges into a list of neighbours for each node.
