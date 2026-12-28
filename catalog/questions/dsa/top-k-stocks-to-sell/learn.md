## Pattern

Keep the current values in order as they change, with a count for each value, so a query reads only the few at the top.

## Key insight

An update moves one stock from its old price to its new one. Remember each stock's current price, and you know exactly which count to lower and which to raise. The prices stay in order, so a query starts at the highest and stops after `k` sales.

## Questions that lead there

1. Show `question`. Stock a gets two prices. Which one counts when the query runs?
2. Prices are never negative. So which stocks do you sell?
3. With no cleverness, how would you answer one query? What does that cost with 50,000 stocks and 50,000 queries?
4. One update arrives. How many prices are out of place now?
5. Someone keeps one sorted row and adds every new price to it. Show `stale-price`, then step through it. What is missing?
6. What must the board remember so that it knows which price to take out?
7. Two stocks cost the same and one of them moves. What has to stay? Show `moves`, then step through it up to the update that sends b to 50.
8. Why does price 20 stay after the first move and go after the second?
9. Now the query. Where do you start, and when do you stop? Show `sell`, then step through it.
10. At price 50 there are two stocks and one sale left. How many do you take?
11. Why can a query never read more than `k` prices?

## Traps

- **Leaving the old price in.** Ask how many prices one stock can have. Let them run `price-overwritten`.
- **Removing a price that another stock still holds.** Ask who else is at that price. Let them run `shared-price-moved`.
- **Counting each price once.** Three stocks at 9 are three sales. Let them run `same-price-ties`.
- **Reading from the lowest price.** Sorted structures usually go from low to high. Let them run `k-one-of-four`.
- **Expecting K stocks to be there.** The loop must also stop when the prices run out. Let them run `k-above-count`.
- **Adding in 32 bits.** A thousand stocks at a billion each pass the limit of a 32-bit integer. Let them run `all-equal-stream`.

## Prerequisites

- Hash maps: reading and changing the value for a key.
- Binary search in a sorted list, or a sorted map from the language's library.
