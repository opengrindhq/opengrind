## Pattern

Greedy order after sorting, proved by an exchange argument.

## Key insight

The day number says how many times a value is counted. If a larger value is bought the day before a smaller one, trading the two days raises the total, and the trade is always allowed. So the best order is every value from smallest to largest.

## Questions that lead there

1. Show `question`. Which items can you buy on day 1? What do you pay for one of them?
2. You buy every item in the end. So what are you really choosing?
3. What if you empty one shop, then the next? Show `one-shop-first`, then step through it. What happens on day 4?
4. In 10 × 3, how many times is the 10 counted? So what does a day number do to a value?
5. Suppose the 10 and the 3 trade days. Show `trade` one stage at a time. How much does the total change, and why?
6. Could the shop rule ever forbid that trade? What if both items were in the same shop? Show `neither-waits`.
7. So what does an order look like when no trade is left to make?
8. Does that order respect every shop? Show `smallest-first`, then step through it.
9. Does the code need to know which shop a value came from?

## Traps

- **Emptying one shop at a time.** Ask: "How many times is that shop's largest value counted?" Let them run `cheap-second-shop`.
- **One item from every shop in turn.** They buy the last column, then the column before it. Ask: "Is the next value always the smallest one left?" Let them run `shop-order-trap`.
- **Counting days from 0.** The first value is lost and every other one is counted once too few. Let them run `one-item`.
- **Sorting from largest to smallest.** Ask: "Which value is counted only once?" Let them run `one-long-shop`.
- **A 32-bit total.** The order is right, but the sum wraps round. Ask: "How big can the total get?" Let them run `large-all-max`.

## Prerequisites

- Sorting a list, and what it costs.
- When a sum needs a 64-bit integer.
- Saying why a greedy choice is safe, at least informally.
