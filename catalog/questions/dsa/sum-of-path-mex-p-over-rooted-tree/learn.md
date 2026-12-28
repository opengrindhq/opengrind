## Pattern

Rerooting on a tree: count the paths that go down from every node, then pass counts from each parent to its children to add the paths that climb.

## Key insight

Only 2, 3, 5 and 7 can divide a value, so a path is one of 16 sets of covered primes. Putting a node in front of a path adds that node's primes to its set. All paths with the same set move together, so each node keeps 16 counts in place of a list of paths.

## Questions that lead there

1. Show `question`. Which values does the path from node 3 to node 2 hold, and why is its prime 7?
2. How would you get every total with no cleverness? Show `every-start`, then step through it.
3. How many node visits is that for 100,000 nodes?
4. Values stop at 10. Which primes can ever divide one? How many different sets of them are there?
5. Two paths from the same node cover the same primes. Can their answers differ? What if one more node is put in front of both?
6. You know the counts for a node's children. How do you get its own? Show `count-down`, then step through it.
7. After that pass, which node has all its paths? What are the others missing?
8. To leave its branch, where must a path from `c` go first? What does the parent already know? Show `count-outside`, then step through it.
9. Why must the parent leave out `c`'s own branch?
10. How do two rows of counts become one total? Show `add-up`, then step through it.

## Traps

- **Counting only the paths that go down.** Ask which nodes a lowest node can reach. Let them run `upward-pair`.
- **Forgetting the parent itself.** Its other branches are counted, but not the path that stops at the parent. Let them run `upward-pair`: node 1 gets 2, not 7.
- **Leaving the child's own branch in the parent's counts.** Ask whether a path may climb to the parent and come back down. Let them run `upward-pair`: node 1 gets 12, not 7.
- **Skipping the parent's primes on the way to another branch.** The path between two children runs through their parent. Let them run `example-3`: node 0 gets 17, not 19.
- **Working in number order.** Ask whether a parent always has a smaller number than its child. Let them run `unsorted-parents`.
- **Stopping at 7.** Ask what a path that covers all four primes is worth. Let them run `covers-all-primes`.

## Prerequisites

- Trees, and what a parent, a child and a root are.
- A set stored as the bits of a number, and `|` to join two sets.
- Walking a tree from the root with a list, so that parents come before children.
