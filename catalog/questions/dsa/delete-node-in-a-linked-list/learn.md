## Pattern

Deleting in a singly linked list without the node before: take over the next node's value, then unlink the next node instead.

## Key insight

The link into the given node is out of reach, but the link into the next node is not. Once the given node holds the next value, the next node is the spare one, and we can cut it out.

## Questions that lead there

1. Show `question`. How do you normally remove a node from a linked list, and whose link changes?
2. Can you reach that node here? So what about the given node can you still change?
3. How would you remove an item from the middle of an array? Could the list do the same?
4. Show `shift`, then step through it. After each copy, which value is there twice?
5. How many values did that write, and how many for a list of 1,000 nodes?
6. Go back to the step right after the first copy. What is still wrong with the list?
7. Which node is the spare one now, and who holds the link into it? Show `copy-one`, then step through it.
8. What if only one node follows the given one? Show `near-end`, then step through it.
9. Why does the question promise that the given node is never the last?

## Traps

- **Changing the link before copying.** Ask: "Which node does your code read the value from now?" Let them run `middle-node`.
- **Cutting off the last node when it comes right after the given one.** Ask: "Which value did you lose, and which one is still there?" Let them run `second-to-last-trap`.
- **Copying the value and stopping there.** Ask: "How many nodes does the list have now?" Let them run `two-nodes`.

## Prerequisites

- A singly linked list: each node has a value and a link to the next node.
- Removing a node by linking the node before it to the node after it.
