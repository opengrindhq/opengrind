## Pattern

Dynamic programming over prefixes, with a min-heap that finds the smallest candidate as we sweep from left to right.

## Key insight

Some chosen order serves the last dish of a prefix. The rest of the set only has to serve the dishes before that order starts, and that cost is already known. The order's total never changes after that, so it joins a heap once and leaves when the order has ended.

## Questions that lead there

1. Show `question`. Which orders would you buy here, and what do they cost?
2. What goes wrong if we always buy the cheapest order for the first dish not served? Show `cheap-start`, then step through it.
3. Show `last-order` at its first stage. Which orders could serve the last dish? Suppose we buy one. What is still left to serve?
4. Show the rest of `last-order`. How is what's left like the question we started with?
5. If we know the cheapest cost for every shorter prefix, how do we get the next one? Show `every-order`, then step through it.
6. Read along the bar of the order that serves three dishes. What do you notice about its totals?
7. How many checks is that for 100,000 dishes and 100,000 orders? Which of them could we save?
8. If each order's total is worked out only once, when can we do that? What must we find quickly at each dish?
9. Show `sweep`, then step through it. When the front has ended, why is it safe to drop it for good?
10. The answer is 8. Which box was it built on, and why was it not the box right before the last one?

## Traps

- **Buying the cheapest order each time.** Ask what the leftover dishes will cost. Let them run `cheap-start-trap`.
- **Using only the orders that end exactly at this dish.** An order may reach past it. Ask which order ends at dish 0. Let them run `example-1`.
- **Dropping only one ended order.** Ask how many ended orders can come to the front, one after another. Let them run `example-4`.
- **Comparing prices instead of totals.** Ask what the dishes before this order cost. Let them run `single-dish-steps`.
- **Adding to the previous box.** The price goes on top of the box just before the order starts, not the latest box. Let them run `example-4`.

## Prerequisites

- Filling a list of answers from small cases to large ones.
- Heaps (priority queues): push, look at the front, and pop.
