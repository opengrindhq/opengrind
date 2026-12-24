## Pattern

Fast and slow pointers to find the middle of a linked list, then turning the second half round so that both ends can be walked inwards.

## Key insight

As one twin moves forward through the first half, the other moves backward through the second. Turn the links of the second half, and both moves are one link.

## Questions that lead there

1. Show `question`. Which node is the twin of the first one? Of the second?
2. You are at the head. How do you get to its twin, and then to the next pair? Show `walk`, then step through it.
3. How many links does each pair cost, and how many is that for 100,000 nodes?
4. What would let you read any node at once? Show `copy`, then step through it. What does it cost?
5. In which order does the array read the second half? What stops the list from being read that way?
6. To change that half, you need its first node. How could two walkers at different speeds find it in one walk? Show `middle`, then step through it.
7. Where do you point each node of the second half, and what must you save before that? Show `turn`, then step through it.
8. Two walkers now start on the two ends. Why are they on twins at every pass? Show `pairs`, then step through it.
9. Which of the two walkers decides when to stop, and why?

## Traps

- **Adding only the first and last node.** Ask: "Could a pair further in add up to more?" Let them run `middle-pairs-win`.
- **Adding the two largest values.** Ask: "Are those two equally far from the ends?" Let them run `largest-values-trap`.
- **Starting the second half one node late.** Ask: "In a list of two nodes, where does the second half start?" Let them run `two-nodes`.
- **Pairing the halves without turning the second one.** Ask: "Which node does the head meet first, and is it the last one?" Let them run `example-1`.
- **Turning a link before saving the next node.** Ask: "After this link is turned, how do you reach the rest?" Let them run `example-4`.

## Prerequisites

- Walking a linked list by its `next` links.
- Reversing a linked list in place.
