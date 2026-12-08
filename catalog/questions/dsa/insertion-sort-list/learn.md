## Pattern

Build the ordered part one node at a time, splicing each arriving node into its place.

## Key insight

The nodes already in order form a run. The next node goes in front of the first node in that run that is bigger than it. Only the links around that spot change, and a dummy node in front of the head makes the front case the same as every other case.

## Questions that lead there

1. What does the ordered part look like after one node? After two?
2. Where does the next node belong in the ordered part? How would you find that spot?
3. Which links change when a node moves into the middle of the run?
4. What happens when the node belongs in front of the first node? How can the code avoid a special case?
5. Once you have moved a node, what do you still need to remember to reach the rest of the list?

## Traps

- **Comparing only with the first node of the run.** Ask: "Where does a value go if it is bigger than the first node but smaller than the third?" Let them run `mixed-four-deep`.
- **Stopping one node short of the end.** Ask: "What does your walk do when the new value is bigger than every node in the run?" Let them run `tail-grows-off-by-one`.

## Prerequisites

- Linked lists: following next links and changing them.
- Why a placeholder node in front of the head removes a special case.
