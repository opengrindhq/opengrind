## Pattern

Traversal of a linked list: visit each node once, from the head, carrying a small running answer.

## Key insight

The list doesn't know its length, so every node must be visited. One number is enough to remember the visit: add 1 for each node, and stop when there is no node left.

## Questions that lead there

1. Show `question`. You hold only the head. What does one node know about the rest of the list?
2. Can you tell from the head alone how many nodes there are? Why not?
3. What do you know that does store its own length? How could you use it here? Show `copy-out`, then step through it.
4. How much extra memory is that for 100,000 nodes?
5. After the copy, which of the array's values did we read? What did we really need from it?
6. So what is the least you could keep while visiting the nodes?
7. What should that number be before the first node, and why?
8. You are on a node. Which two things do you do, and in which order? Show `count-along`, then step through it.
9. On the last step, is the node holding 8 counted before or after the list runs out?
10. What does your loop do when the list is empty?

## Traps

- **Starting at one.** Ask how many nodes have been counted before any is visited. Let them run `empty-list`.
- **Looping while there is a next node.** Ask which node has no next node, and whether it was counted. Let them run `single-node`.
- **Stopping at a zero value.** Ask what marks the end: a value, or a missing node? Let them run `two-zeros`.
- **Counting different values.** A set keeps equal values once. Ask whether two nodes with the same value are one node. Let them run `all-equal`.

## Prerequisites

- What a linked list node holds: a value and a link to the next node.
- A loop that runs while a condition holds.
