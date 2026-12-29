## Pattern

Walk a linked list to the node before a gap, starting from a dummy node in front of the head, then change the links at the gap.

## Key insight

An insert changes only one gap, and the link to change belongs to the node before it. From a dummy node in front of the head, `k` steps always lead to that node, so position 0 needs no case of its own.

## Questions that lead there

1. Show `question`. How many nodes stand in front of the green one? Which old link is missing from the second list?
2. How would you do this with an array? Show `copy`, then step through it.
3. How many nodes did that make to add one? How many old nodes had to change?
4. To put a node into a gap, whose link has to change: the node before the gap, or the node after it?
5. If three nodes must stay in front, which node is just before the gap?
6. Which node is before the gap when `k` is 0? What could we add so that there always is one?
7. Show `splice`. Step through it up to the third step of the walk. How many steps reach the right node, and why exactly that many?
8. Two links are left to write. Which one would you write first? Step through the rest.
9. What happens in the other order? Show `wrong-order`, then step through it.
10. Now set `k` to 0. How many steps does the walk take, and which node should we return? Show `front`, then step through it.
11. What takes time here: the walk, or the two links?

## Traps

- **Walking k steps from the head.** Ask how many nodes are counted before the first step. Let them run `typical-middle`.
- **Replacing the old link before copying it.** Ask what still leads to the rest of the list. Let them run `two-middle`.
- **Returning the old head.** Ask which node is first after an insert at the front. Let them run `example-3`.
- **Walking k - 1 steps from the head and forgetting position 0.** Ask which node is before the first one. Let them run `single-front`.
- **Reading a node of a list that has none.** Ask what the head holds when the list is empty. Let them run `empty-list`.

## Prerequisites

- Walking a singly linked list from its head.
- What a link to the next node is, and what an empty one means.
