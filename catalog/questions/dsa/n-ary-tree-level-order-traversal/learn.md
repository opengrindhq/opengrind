## Pattern

A breadth-first walk that finishes one depth before starting the next, using a queue.

## Key insight

A queue gives nodes back in the order they were found. If you know how many nodes are at the front of the queue right now, you know exactly where one depth ends and the next begins.

## Questions that lead there

1. Which nodes have to be in the same group? Describe them without using the word "depth".
2. If you take nodes off one at a time and add their children to the back, what goes wrong with the groups?
3. How many nodes does the queue hold at the start of a depth? Can you count them before you take any off?
4. Each node can have many children. What does your walk do with the third child of a node?
5. If you used a stack instead of a queue, which sibling would be recorded first?

## Traps

- **Dropping children past the second.** Ask how many children a node here can have. Let them run `wide-root`.
- **Reversing siblings with a stack.** Ask which child a stack gives back first. Let them run `two-in-a-row`.
- **Empty tree.** Ask what the answer is when there are no nodes. Let them run `no-nodes`.

## Prerequisites

- Queues, and what first-in, first-out means.
- Trees as nodes with lists of children.
