## Pattern

Dynamic programming over the front of a queue, where a deque hands over the best start for the last load.

## Key insight

When one more box joins, every start's total goes up by the same amount. So the order of the starts never changes, and only the cheapest one that still fits has to be read.

## Questions that lead there

1. Show `question`. How many trips does a load of the first three boxes make?
2. What does a load cost, in terms of how often the port changes inside it?
3. Is a full ship always best? Try ports 1, 1, 2, 2 with room for three.
4. Look only at the last load. If you knew the fewest trips for the boxes before it, what would you add?
5. Which starts must you try for it? Show `every-start`, then step through it.
6. How many totals is that for 100,000 boxes with loose limits?
7. Show `same-rise`, then step through it. How much does each total change from one row to the next?
8. If one start is cheaper than another in this row, can that flip in the next?
9. Which part of a total belongs to the start alone? What is left when you take the shared part away?
10. A new start has a price no higher than an older one's. When could the older one still be useful?
11. So which starts are worth keeping, and which do you read? Show `front-start`, then step through it.

## Traps

- **Filling every load.** Ask: "What does the third box cost if it goes to a new port?" Let them run `port-pairs-trap`: filling gives 5, the answer is 4.
- **Paying for the change into a load's first box.** The ship comes from storage, not from the last load's port. Let them run `one-box-per-trip`: the mistake gives 11, the answer is 8.
- **Checking only the newest box's weight.** The whole load must fit. Let them run `weight-binds`: the mistake gives 5, the answer is 7.
- **Never letting the front go.** The cheapest start may be over a limit. Let them run `one-port-many-loads`: the mistake gives 2, the answer is 6.

## Prerequisites

- Dynamic programming on a list, where each answer uses earlier ones.
- Running totals, and taking a stretch's total as a difference of two of them.
- A deque: adding and removing at both ends.
