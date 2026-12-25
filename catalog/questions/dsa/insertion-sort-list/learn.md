## Pattern

Insertion sort on a linked list: grow an ordered part one node at a time, linking each new node into its place.

## Key insight

The values in the ordered part only go up. So a new node belongs right before the first value that is not smaller than it, or at the end if there is none. Two links put it there, and a dummy node ahead of the ordered part makes the front the same as every other place.

## Questions that lead there

1. Show `question`. If the first few nodes were already in order, how would you add one more?
2. Show `grow`, then step through it. Where does each node land, and what is true of the values on each side of it?
3. How do you find that place when you can only follow links forward? When is it safe to stop looking?
4. To link a node in, which other node do you need to be standing on? What goes wrong at the front?
5. Show `walk`, then step through it. What does box 0 give you? Why does `prev` look at the node after it?
6. Which links change for one node? Show `links`, then step through it.
7. Which node must you save before changing any link? Which of the two links must you write first, and why?
8. Which list makes the walks longest: one already in order, or one in reverse?

## Traps

- **Comparing only with the first node of the ordered part.** Ask: "Where does a value go if it is bigger than the first node but smaller than the third?" Let them run `mixed-four-deep`.
- **Stopping one node short of the end.** Ask: "What does your walk do when the new value is bigger than every node placed so far?" Let them run `tail-grows-off-by-one`.
- **Losing the nodes still waiting.** The link out of the node being placed is rewritten before the next node is saved. Ask: "After this write, how do you reach the rest of the list?" Let them run `two-ascending`.

## Prerequisites

- Linked lists: following links and changing them.
- Reading a loop with a second loop inside it, and counting its steps.
