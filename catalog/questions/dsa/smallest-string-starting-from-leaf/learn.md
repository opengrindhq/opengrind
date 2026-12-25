## Pattern

Depth-first search that carries the path down, and compares finished words at the leaves.

## Key insight

A word is ready to compare only when it runs from a leaf all the way to the root. So keep one row of letters for the current path, read it back at each leaf, and hold only the best word.

## Questions that lead there

1. Show `question`. Which node gives the first letter of a word, and which gives the last?
2. We can only walk down from the root. In what order do the letters of a word reach us?
3. So what must happen at each leaf? Show `collect`, then step through it.
4. How many words are held at the end of that walk? How many do we need?
5. What if each node handed up only the smaller word from its children? Show `one-per-node`, and stop at the node `b` just below the root.
6. Which word was dropped there? How do the two words end once the root's letter is added?
7. So when is it safe to drop a word?
8. How could all the paths share one row of letters? Show `keep-best`, then step through it.
9. At the last leaf, one letter in the row is crossed out. Where did it come from, and why is it never read?
10. A chain can be 8,500 nodes deep. What would recursion do there, and what does our own stack change?

## Traps

- **Reading each word from the root.** Ask which node gives the first letter. Let them run `two-nodes`.
- **Taking the shortest word first.** Ask whether a shorter word is always smaller. Let them run `shorter-trap`.
- **Keeping one word at each node.** Ask what is still to be added to the two words. Let them run `example-4`.
- **Letting the longer word win when one is the start of the other.** Ask which comes first in a dictionary. Let them run `prefix-trap`.
- **Calling a node with one child a leaf.** Ask what makes a node a leaf. Let them run `zz-chain`.

## Prerequisites

- Walking a binary tree, with a stack or with recursion.
- Comparing strings in dictionary order.
