## Pattern

Working up a tree without recursion. List the nodes in level order, then go through the list backwards, so each node is finished before it is added into its parent.

## Key insight

A child always lands later in the level-order list than its parent. Read from the end, the list gives every child first. So each total is complete when it is added upward.

## Questions that lead there

1. Show `question`. What is the sum for node 2? Which values go into the root's sum?
2. You could walk everything below each node and add it up. In a long chain, how often is the bottom value read?
3. If you already had the sum for each child, what would a node still have to add?
4. So which must be finished first, a node or its children?
5. The answer is wanted in level order. How would you list the nodes that way? Show `note-parents`, then step through it.
6. Can a child ever be in a higher row than its parent? Why not?
7. Then in which direction should you read the list? Show `add-upward`, then step through it.
8. When the purple node is added, how do you know its total is finished?
9. What if you went from the front? Show `too-early`, then step through it. Which values never reach the root?
10. How many times is each node handled in all?

## Traps

- **Going through the list from the front.** Ask: "Has everything below this node been added yet?" Let them run `zigzag`.
- **Skipping a child whose total is negative.** Ask: "Is that total part of the sum above it?" Let them run `mixed-signs`.
- **Listing only the left child.** Ask how many entries the answer should have. Let them run `right-chain`.
- **Adding up every subtree from nothing.** Ask how often the bottom value of a chain is read. Let them run `deep-chain`.

## Prerequisites

- Binary trees, and reading a tree given as a level-order list with `null` for a missing child.
- Listing a tree level by level.
- Using a position in one list to look up a value in another.
