## Pattern

Depth-first search on a tree, carrying the state of the current path and undoing it on the way back up.

## Key insight

A child's path is its parent's path plus one value. So one set, kept equal to the current path, answers every node with one lookup, and a repeat rules out the whole branch below it.

## Questions that lead there

1. Show `question`. Which numbers in the list are values, and which are numbers of children?
2. How do you know how many values to read next? Show `read-list`, then step through it.
3. Now judge one node. What do you need to know about the nodes above it?
4. How would you check every node with no cleverness at all? Show `check-paths`, then step through it.
5. What does that cost when the tree is one chain of 100,000 nodes?
6. How does a child's path differ from its parent's path? What could you carry down with you?
7. You meet a value that is already on the path. What does that say about the nodes below?
8. You finish a branch and go back up. What must change before you start the next one?
9. Show `one-walk`, then step through it. At node 4, why is the 8 not in the set any more?
10. What goes wrong if no value is ever taken out? Show `never-taken-out`, then step through it.

## Traps

- **Never taking a value out.** The set then holds other branches too. Let them run `sibling-repeat-trap`.
- **Comparing with the parent only.** A value can repeat from higher up. Let them run `loop-back-value`.
- **Going on below a repeat.** A node with a new value can still have a repeat above it. Let them run `zero-chain-repeat`.
- **Recursion on a long chain.** 100,000 nested calls can overflow the call stack. `deep-chain-100k` is that chain.

## Prerequisites

- Walking a tree from the root.
- A hash set: add, remove, and look up a value.
- A stack, or recursion.
