## Pattern

Sort by priority, then binary search on the answer: find how many full rounds the stock can pay for.

## Key insight

After some number of full rounds, each customer holds that many units, or their whole request if it is smaller. So one sum gives the cost of any number of rounds, and nobody has to deal them out.

## Questions that lead there

1. Show `question`. Who gets units first, and what is left for the others?
2. When the stock runs out part of the way through one bid, what happens to every lower bid? Show `by-bid`, then step through it.
3. Three customers all bid 7, and they ask for 3, 1 and 5 units. There are 6 units. Who gets what? Show `rounds`, then step through it.
4. How many units might you hand out this way, with a stock of a billion?
5. When does a bid need no rounds at all?
6. After 2 full rounds, how many units does each of the three customers hold? Can you say it without dealing them?
7. So how many units do 3 full rounds need? If that is more than the stock, what about 4 rounds?
8. Which number of rounds would you test first, and what does one test settle? Show `count-rounds`, then step through it.
9. Two full rounds use 5 of the 6 units. Who gets the last one? Show `last-units`, then step through it.
10. A fourth customer bids 2 and asks for 0 units. The stock is gone before anyone reaches them. Are they short?

## Traps

- **Serving a tied customer in full.** Ask whether the first of two equal bids may take everything. Let them run `tie-share-trap`.
- **Forgetting the units after the last full round.** Ask what happens to a stock that doesn't divide into full rounds. Let them run `max-bid-tie`.
- **Giving those units to the wrong customers.** Reversing an ascending sort puts equal bids in reverse index order. Ask who is first in the last round. Let them run `example-4`.
- **Splitting the stock evenly once.** Ask where the units go that a small request doesn't need. Let them run `example-2`.
- **Rounding the middle down.** Ask what the middle is when the two ends are next to each other, and whether the range then shrinks. Let them run `tie-odd-split`.
- **Returning the indices in bid order.** Ask in what order the short customers are found. Let them run `priority-chain`.
- **Calling everyone short once the stock is gone.** Ask about a customer who asked for nothing. Let them run `example-3`.

## Prerequisites

- Sorting indices by a value, and what a stable sort keeps.
- Binary search over a range of numbers.
- Adding up the smaller of two numbers over a list.
