## Pattern

Walk to a gap in a linked list, then set the few pointers around it. In a doubly linked list, that means both directions.

## Key insight

An insert changes only one gap. The new node needs its `prev` and `next`, the left neighbour needs a new `next`, and the right neighbour needs a new `prev`. Every other pointer is already right, so no other node is touched. At position 0 there is no left neighbour, and the new node becomes the head.

## Questions that lead there

1. Show `question`. Which pairs of neighbours are the same in both lists? Which pair was split?
2. You could copy the values into an array, insert there and build a new list. How many new nodes does that make? How many are needed?
3. Show `links`. Which node is on the left of the gap, and which is on its right?
4. Which pointers does the new node need?
5. Which old pointers lead to the wrong node now? Step through the rest of `links`.
6. Suppose you set only the new node's two pointers and the left neighbour's `next`. Read the list from both ends. Show `one-way`, then step through it.
7. How do you reach the left neighbour when all you hold is the head? How many moves is that? Show `walk`, then step through it.
8. In `walk` the new node goes after the last one. Which of the four pointers has no node to live in?
9. What is different when `k` is 0? Which node should the function return? Show `front`, then step through it.
10. What takes time here: finding the gap, or setting the pointers?

## Traps

- **Leaving out the right neighbour's prev.** Ask what you read when you go from the last node back. Let them run `middle-trap`.
- **Returning the old head.** Ask which node is first after an insert at the front. Let them run `front-trap`.
- **Walking k moves instead of k - 1.** Ask which side of the new node before should be on. Let them run `example-1`.
- **Counting positions from 1.** Ask whether position 1 is the first node or the second. Let them run `example-1`.
- **Changing before.next first, then reading it to find the right neighbour.** Ask where it leads by then. Let them run `middle-trap`.
- **Setting a prev on a node that isn't there.** Ask what after holds when the new node goes last. Let them run `example-3`.

## Prerequisites

- Walking a singly linked list from its head.
- What a pointer to a node is, and what an empty one means.
