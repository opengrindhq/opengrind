## Pattern

Two pointers moving through a linked list a fixed gap apart, so the back one lands on a place counted from the end.

## Key insight

The k-th node from the end is always k - 1 links before the last node. So keep two markers that far apart: when the front one is on the last node, the back one is on that node.

## Questions that lead there

1. Show `question`. Which of the two nodes is easy to reach, and why is the other one hard?
2. Where would a count from the end be easy? What if you copied every value into an array? Show `copy`, then step through it.
3. In an array of n values, which index is k places from the start, and which is k from the end?
4. What does the array cost, and how many of its values did you need to move?
5. How many links lie between the k-th node from the end and the last node? Does that depend on the length?
6. Keep one marker that many links behind another and move both. Where is the back one when the front one is on the last node?
7. You already walked k - 1 links to reach the k-th node from the start. How does that give you the gap? Show `walk`, then step through it.
8. What if k is past the middle? Which marker comes first in the list then, and does the code care? Show `far-k`, then step through it.
9. What happens when both counts reach the same node?

## Traps

- **Running the scout off the end.** Then the back marker goes one node too far. Ask where the scout must stop. Let them run `trap-second-from-end`.
- **Moving the first marker instead of a scout.** Then the k-th node from the start is lost, and the last node is swapped instead. Let them run `ends-differ`.
- **Expecting the node counted from the start to come first.** Ask what happens when k is more than half the length. Let them run `k-past-the-middle`.
- **Swapping with two plain assignments.** The first one overwrites a value before it is saved. Ask what the second one then copies. Let them run `two-nodes`.

## Prerequisites

- Linked lists: following `next`, and knowing the last node by its empty link.
- Swapping two values with a spare variable.
