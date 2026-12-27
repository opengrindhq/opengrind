## Pattern

A simulation with two heaps: the waiting buys with the highest price on top, and the waiting sells with the cheapest on top.

## Key insight

Only the best price on the other side can decide a match. If the cheapest sell costs too much for a buy, every other sell does too. So each side needs only its best batch in reach, and a whole batch is filled at once.

## Questions that lead there

1. Show `question`. The second batch sells at 2. Which waiting orders does it meet, and how many are left?
2. The third batch sells at 9. Why does it have to wait?
3. A batch can hold a billion orders. Do we need to place them one at a time?
4. A batch of 5 meets a waiting batch of 3 at a good price. How many are filled, and what is left of each?
5. Show `ladder`. A new buy arrives and many sells wait. Which one do you look at first?
6. If that one is too dear, what do you know about all the others?
7. Finding the best one by scanning costs how much, for 100,000 batches?
8. What keeps the best item of a changing group ready? What should be on top for the buys, and for the sells?
9. Step through `ladder`. When the last batch arrives, why doesn't it stop after its first match?
10. Look at the final backlog. Could a waiting buy ever be priced above a waiting sell? Step through `one-match` to see a version where it happens.
11. How many times can the matching loop run in total?

## Traps

- **Matching only once.** Ask: "The new batch still has orders left. Can it match again?" Let them run `one-buy-two-sells-trap`.
- **Throwing away a batch that is only partly filled.** Ask: "Two of the three waiting orders are left. Where do they go?" Let them run `partial-fill-twice`.
- **Taking the wrong end.** Ask: "A sell arrives and two buys wait. Which buy is the best one to try, the highest or the lowest?" Let them run `example-4` with the lowest buy on top.
- **Refusing an equal price.** Ask: "A buy at 3 meets a sell at 3. Does it match?" Let them run `example-3`.
- **Forgetting the remainder.** Ask: "How big can the final sum get?" Let them run `sum-past-modulo-trap`.

## Prerequisites

- A heap: reading the top, adding an item and removing the top.
- Turning a min-heap into a max-heap, by storing negative prices or passing a comparison.
- What a remainder modulo a number is.
