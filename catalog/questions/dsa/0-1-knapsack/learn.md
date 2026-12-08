## Pattern

Process the items one at a time, keeping the best value for each room size in a single row that later items update.

## Key insight

Each item can be taken or left out. If the rows for the room left are already the best for the earlier items, the new item only needs to check one more choice for each room. Going from the largest room down means each item is counted at most once.

## Questions that lead there

1. For the last item, what are the two choices, and what room does each leave?
2. Is the highest value per unit of weight always the right first pick? Try three items to check.
3. If you keep the best value for every room size, how does one new item change those values?
4. In which order should the room sizes be updated, so an item already used is not used again?
5. What would go wrong if you updated the rooms from the smallest up?

## Traps

- **Picking by ratio.** Ask whether the best item per weight always leaves room for the best total. Let them run `ratio-trap`.
- **Picking by value.** Ask whether one big item can block two smaller ones. Let them run `big-prize`.
- **Going up through the rooms.** Ask whether the same item could be counted twice. Let them run `reuse-trap`.

## Prerequisites

- Arrays and loops with a fixed step, including going backwards.
- Greedy choices, and why they can fail when items cannot be split.
