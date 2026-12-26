## Pattern

A dummy node in front of a linked list, and one walk that removes nodes by changing links, with a hash set to decide which ones go.

## Key insight

A set of the values in nums makes each check one lookup. Removing a node means linking the last kept node past it. So remember that node as tail, and move tail only when a node stays. An extra node in front makes the head an ordinary case.

## Questions that lead there

1. Show `question`. For one node, what decides whether it stays?
2. If you search nums again for every node, how much work is that on two long inputs? What would make each check quick?
3. To take a node out, whose link has to change?
4. The node just before may have been removed too. So which node do you need to remember?
5. Which node of the list has no node before it? How could you give it one? Show `walk` at its start.
6. Step through `walk`. When does tail move, and when does it stay?
7. After a removal, has the next node been checked? Show `skipped-node`, then step through it.
8. When the walk ends, why is head the wrong thing to return?

## Traps

- **Never checking the head.** Ask what happens if the first node's value is in nums. Let them run `remove-head`.
- **Jumping over the next node.** Ask which nodes have been checked right after a removal. Let them run `adjacent-removals`.
- **Returning head.** Ask what head still names after the first node has gone. Let them run `single-drop`.

## Prerequisites

- Linked lists: a node holds a value and a link to the next node.
- Removing a node by linking the one before it to the one after it.
- Hash sets: checking whether a value is there in constant time on average.
