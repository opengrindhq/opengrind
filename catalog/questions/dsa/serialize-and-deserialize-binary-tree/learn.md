## Pattern

Walk the tree level by level with a queue, writing a placeholder for every missing child. Read it back with the same queue.

## Key insight

A list of values can't say where the gaps were. Once every node puts exactly two child slots in the queue, gaps included, its two tokens come later in the string, in queue order. So a reader with the same queue always knows which node the next two tokens belong to.

## Questions that lead there

1. Show `question`. What must the string hold so a fresh codec can rebuild this exact tree?
2. Suppose you write only the values, level by level. Show `values-only`, then step through it. Where does 1 end up, and why?
3. Can you find two different trees that write the same list of values?
4. So what else must the string say about node 3?
5. If you visit the tree level by level, what holds the nodes still waiting their turn?
6. Show `write-level-order`, then step through it. What does an empty box in the queue turn into?
7. How many tokens does each node add after itself, later in the string?
8. The reader takes the first token as the root. Which node should get the next two tokens? Show `rebuild`, then step through it.
9. Why does the reader's queue match the writer's, even though it never holds a gap?
10. How long is the string for a tree of n nodes? What does it cost to write and to read?

## Traps

- **Writing only the values.** Ask: "How would the reader know that 1 is a right child?" Let them run `right-gap`.
- **Reading the right child before the left.** Ask which token the writer put first for each node. Let them run `five-balanced`.
- **Reading children for a gap.** A `#` has no tokens of its own. Ask what the reader would take if it queued the gap too.
- **Recursion on a deep tree.** A depth-first version is fine in idea, but ask what happens on `deep-chain`, a line of 9,000 nodes.
- **The empty tree.** Ask what the string is for no tree at all, and what the reader does with it.

## Prerequisites

- A queue: first in, first out.
- Binary trees, with left and right children that may be missing.
- Splitting a string on a separator and joining a list into one.
