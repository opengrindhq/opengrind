## Pattern

Sort, then compare neighbours. On a line, a gap that is too wide splits everything on its left from everything on its right.

## Key insight

Any link that crosses a gap is at least as long as the gap. So one gap above the threshold cuts the line, and only the gaps between neighbours need checking.

## Questions that lead there

1. Show `question`. Nodes 1 and 2 are 6 apart and the threshold is 3. Can they still be connected?
2. If you already knew which nodes belong together, how would you answer a query?
3. How would you find one whole group, starting from one node? Show `spread`, then step through it.
4. How many distances did that measure for six nodes? How many for 100,000?
5. Now look at the nodes from left to right. Show `wide-gap` up to the wide gap. Is there any node inside it?
6. Could a link jump over that gap? How long would it have to be? Now show the link across it.
7. So which distances are enough to find every group? Show `walk`, then step through it.
8. What happens to the group number after a small gap? After a wide one?
9. The queries use node numbers. Where must each group number be stored? Show `ask`, then step through it.

## Traps

- **Walking the nodes in input order.** Ask: "Are two neighbours in the list neighbours on the line?" Let them run `unsorted-trap`.
- **Comparing with the first node of the group.** Ask: "How long can a chain get, if each link is short?" Let them run `rising-line`.
- **Checking only the distance between the two nodes of a query.** Ask what happens when there are nodes in between. Let them run `chain-in-scrambled-order`.
- **Cutting when the gap equals the threshold.** Ask whether "at most" includes the threshold itself. Let them run `two-nodes-at-threshold`.
- **Storing groups by place in the sorted list.** Ask: "The query says node 2. Where is its group?" Let them run `mixed-groups`.

## Prerequisites

- Sorting a list of indices by a value they point at.
- What it means for things to be connected through a chain.
- Comparing each item of a list with the one before it.
