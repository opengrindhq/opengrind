## Pattern

Linear traversal of a linked list: one variable walks from the head, link by link, until it finds the value or runs out of nodes.

## Key insight

The node you are on holds the link to the next one, so the walk never goes back to the head. One match proves a 1, but only the end of the list proves a 0.

## Questions that lead there

1. Show `question`. You are given only the head. How would you read the value of the fourth node?
2. Say we treat the list like an array and look up position 0, then 1, then 2. Show `by-position`, then step through it.
3. Which nodes were visited more than once? How many links would that follow for 100,000 nodes?
4. After comparing a node, what do you already have in hand that leads to the next one?
5. So where should the next step start? Show `walk`, then step through it.
6. The match is found before the end of the list. Do the nodes after it matter?
7. Now look for a value the list doesn't hold. After the first node misses, can you say 0? Show `walk-miss`, then step through it.
8. What should the loop test, so that the last node is compared too? Show `stops-early`, then step through it.
9. What are the time and space of the walk?

## Traps

- **Looping while the next node exists.** The last node is never compared. Ask what happens on a list of one node. Let them run `single-hit`, then `example-4`.
- **Returning 0 at the first node that misses.** Ask: "What does this one node tell you about the others?" Let them run `example-1`.
- **Looping until the value matches, with no test for the end.** Ask what the walk does when the value isn't there. Let them run `single-miss`.
- **Stopping at a value larger than the one wanted.** That needs values in increasing order, and nothing promises that. Let them run `unsorted-hit`.
- **Testing the node's value instead of the node.** In Python and JavaScript, a loop that runs while the value is true stops at a 0. Let them run `zero-hit`.

## Prerequisites

- What a linked list node holds: a value and a link to the next node.
- A loop that ends when there is no next node.
