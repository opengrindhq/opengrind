## Pattern

Walk to a node in a linked list, then turn the pointers that lead to it. In a doubly linked list, that means one from each side.

## Key insight

Only two pointers lead to a node: the `next` of its left neighbour and the `prev` of its right neighbour. Turn both past it and it is out of the list. The node's own `prev` and `next` give both neighbours, so the walk can stop on the node itself. At position 0 there is no left neighbour, so the head moves instead.

## Questions that lead there

1. Show `question`. Which pairs of neighbours are the same in both lists? Which two nodes become neighbours?
2. You could copy the values into an array, leave one out and build a new list. How many new nodes does that make? How many are needed?
3. Show `links`. Which pointers in the list lead to the red node? Now show the two.
4. If you stand on the red node, how do you find its neighbours?
5. Where should each of the two pointers lead now? Step through the rest of `links`.
6. The red node still points at its neighbours. Why does that do no harm?
7. How do you reach the node when all you hold is the head? How many moves is that? Show `walk`, then step through it.
8. Suppose you change only the left neighbour's `next`. Read the list from both ends. Show `one-way`, then step through it.
9. What leads to the node at position 0? Which node should the function return? Show `front`, then step through it.
10. What is missing when you remove the last node? Show `last`, then step through it.
11. A list has one node, and it is removed. Is there any pointer to set? What still changes?
12. What takes time here: finding the node, or turning the pointers?

## Traps

- **Leaving out the right neighbour's prev.** Ask what you read when you go from the last node back. Let them run `middle-of-five`.
- **Returning the old head.** Ask where the old head's next still leads. Let them run `first-of-three`.
- **Leaving the new head's prev as it was.** Ask what the prev of a first node should hold. Let them run `example-2`.
- **Setting a prev on a node that isn't there.** Ask what stands on the right of the last node. Let them run `tail-of-two`.
- **Counting positions from 1.** Ask whether position 1 is the first node or the second. Let them run `example-1`.
- **Moving the variable instead of a pointer.** Setting node to node.next only changes which node the code looks at. Ask which node's pointer changed. Let them run `example-1`.

## Prerequisites

- Walking a singly linked list from its head.
- What a pointer to a node is, and what an empty one means.
