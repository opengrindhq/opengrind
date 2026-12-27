## Pattern

Topological sort, done twice: once on the items, and once on the groups with each group treated as one block.

## Key insight

An arrow between items of two different groups orders the whole groups, because a group can't be split. So the block order settles every arrow between groups, and the item order settles every arrow inside one. Put the blocks down in block order, each with its items in item order.

## Questions that lead there

1. Show `question`. What does an arrow mean here, and what does a coloured box mean?
2. Forget the boxes. Which items could go first, and how do you know?
3. Once an item is placed, which others could become free? Show `items-alone`, then step through it. Before each step, ask which item becomes free.
4. At the end of `items-alone`, which rule is obeyed and which one is broken?
5. What if we pull each group together where its first item stands? Is item 3 still before item 1?
6. Item 3 must come before item 1, and they are in different groups. What does that say about item 4 and item 2?
7. What should we do with an item that has no group?
8. Show `lift`, then step through it. Before each step, ask whether this arrow adds one between the blocks.
9. You have blocks with arrows between them. Which steps that you already know put them in order?
10. We have an item order and a block order. What does each one decide? Show `place`, then step through it.
11. Can the items have an order while the blocks have none? Show `deadlock`, then step through it.
12. How does the code notice that an order could not be built?

## Traps

- **Lining the groups up by number.** Ask: "Which group has to come first here?" Let them run `cross-group-trap`.
- **Placing each group where its first item stands in the item order.** Ask: "Does the item order know which group must go first?" Let them run `example-4`.
- **Checking only the items for a circle.** Ask: "The items can be lined up. Can the groups?" Let them run `group-cycle`.
- **Treating all items with no group as one group.** Ask: "Must those items stand side by side?" Let them run `ungrouped-sandwich`.
- **Adding an arrow from a group to itself.** Ask: "Both items are in the same group. What would that group be waiting for?" Let them run `example-1`.

## Prerequisites

- Graphs with arrows, stored as a list of the next nodes for each node.
- Topological sort on one graph, by taking nodes that nothing points at.
