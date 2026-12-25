## Pattern

Binary search on a search tree: follow one path from the root, and remember the smallest value so far that fits.

## Key insight

A node that is at least the key is a candidate, and only its left side can hold a smaller one. A node below the key rules out itself and its whole left side. So each comparison leaves one side to search, and the last candidate is the answer.

## Questions that lead there

1. Show `question`. The key is 5, and it isn't in the tree. Which values are at least 5? Which of them is smallest?
2. How would you answer without using the order of the tree? Show `every-value`, then step through it.
3. Look at 10, 12 and 14. Once you know that 8 fits, could any of them be the answer?
4. A node is at least the key. Which side could hold a smaller value that also fits?
5. A node is below the key. What do you know about everything on its left?
6. So where do you go in each case, and what do you remember? Show `one-side`, then step through it.
7. When 6 replaces 8, the code never compares them. Why is 6 sure to be smaller?
8. The key is 15. What should come back, and what must `best` start at? Show `nothing-fits`.
9. When the path ends, is the last node always the answer? Show `last-node`.
10. How many nodes are read in a balanced tree? In a tree that is one long chain?

## Traps

- **Answering with the last node.** Ask whether a node passed earlier could be the answer. Let them run `ancestor-answer`.
- **Going right after a candidate.** Ask which side could still hold a smaller value that fits. Let them run `left-subtree-answer`.
- **Finding the floor instead.** Ask whether the answer is above the key or below it. Let them run `between-left-values`.
- **Skipping a value equal to the key.** Ask what "at least" says about a node equal to the key. Let them run `key-equals-node`.
- **Starting at 0 instead of -1.** Ask how the caller would tell "none" from a real 0. Let them run `example-2`.

## Prerequisites

- The order of a search tree: smaller values on the left, larger ones on the right.
- Following a path down a tree with a loop.
