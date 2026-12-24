## Pattern

A dummy node in front of a linked list, so every real node has a node before it, and one walk that removes nodes by changing links.

## Key insight

Removing a node means changing the link of the node before it. So stand on a node that stays and check the one after it. Move only when that next node stays too. An extra node in front makes the first node an ordinary case.

## Questions that lead there

1. Show `question`. Which nodes have to go, and what must change to take one of them out?
2. Suppose the rest of the list were already clean. What would be left to decide about the first node?
3. Show `from-the-end`, then step through it. How many calls are waiting at the start, and what does that cost on a long list?
4. Now do it in one walk. Which node do you need to stand on to remove the one after it?
5. Which node of the list has no node before it? How could you give it one? Show `walk` at its start.
6. Step through `walk`. When does cur move, and when does it stay?
7. After a removal, has the new next node been checked? Show `moved-on`, then step through it.
8. When the walk ends, why is head the wrong thing to return?

## Traps

- **Never checking the first node.** Ask which step would remove it if the walk began on head. Let them run `head-match`.
- **Moving on after a removal.** Ask whether the new next node could match too. Let them run `run-of-matches`.
- **Returning head.** Ask what head still names after the first node has gone. Let them run `single-removed`.

## Prerequisites

- Linked lists: a node holds a value and a link to the next node.
- Removing a node by linking the one before it to the one after it.
- Recursion, for the first approach only.
