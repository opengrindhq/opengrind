## Pattern

A monotonic stack: one pass from left to right that keeps only the nodes a later value could still move.

## Key insight

When a value arrives, the smaller values right before it all belong on its left side. They sit on top of the stack, smallest first. The last one popped is the largest, so it is the left child, and it already holds the others.

## Questions that lead there

1. Show `question`. Which value must be the root? What goes on each side of it?
2. How do you build each side? Show `split`, then step through it.
3. How many times was 1 read? What does that cost on a list of 1,000 rising values?
4. Now read from left to right and keep a correct tree so far. 6 is the tree, and 10 arrives. Where does 6 go?
5. After 10, the values 3 and 1 arrive. Where does each one hang, for now?
6. Then 8 arrives. Which earlier nodes must move, and which must stay? Why does 10 stay?
7. Of the nodes that move, which one is the direct left child of 8? Where does the other one hang?
8. Which nodes can a later value still move? In what order do you check them? Show `one-pass`, then step through it.
9. 8 took off two nodes. Why is the whole pass still linear?

## Traps

- **Popping only once.** A new value can be larger than several open nodes. Ask what happens to the second one. Let them run `pop-two-trap`.
- **Keeping the first popped node.** It is the smallest of them, so the larger ones are lost. Ask which one should be the direct child. Let them run `first-popped-trap`.
- **Forgetting to link to the node left on top.** The new node is pushed but hangs from nothing. Ask who its parent is when nothing is popped. Let them run `strict-fall`.

## Prerequisites

- Binary trees: a root, left and right children, and subtrees.
- A stack: a list where you add and remove only at the end.
