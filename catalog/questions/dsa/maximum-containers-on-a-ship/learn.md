## Pattern

Count what each limit allows on its own, with one sum each, and take the lower count.

## Key insight

The load can't pass either limit, and a load the size of the lower count obeys both. So the lower count is the answer.

## Questions that lead there

1. Show `question`. What are the two things that can stop you from loading one more container?
2. How would you find the answer by loading the ship? Show `one-by-one`, then step through it.
3. Why does the eighth container stay off, when two cells are still empty?
4. Does it matter which container you load next?
5. How many steps could that take on a deck of 1,000 by 1,000 cells?
6. Forget the weight. How many containers can the deck hold? Show `two-limits` up to the deck's count.
7. Forget the deck. How many containers can weigh 30 or less in total, at 4 each? Should you round up or down? Step once more.
8. You have both counts. Which one decides, and why can you always load that many? Step to the end.
9. Can the deck be the one that decides? Let them predict the second example, then step through `full-deck`.
10. What happens when one container weighs more than the limit? Ask what the division gives on `example-3`.

## Traps

- **Leaving out the deck.** Ask: "How many containers fit on the deck if they weigh nothing?" Let them run `heavy-cap-small-deck`.
- **Rounding up.** Ask what 8 containers of weight 4 weigh. Let them run `example-1`.
- **Counting one row of the deck as the whole deck.** Ask them to count the cells on the drawn deck. Let them run `example-1`.
- **Stopping when the total equals the limit.** This one is in the loading loop. Let them run `exact-weight`.

## Prerequisites

- Multiplication, and division that rounds down.
- A loop that keeps a running total.
