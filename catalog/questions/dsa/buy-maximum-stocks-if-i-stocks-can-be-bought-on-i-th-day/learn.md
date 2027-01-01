## Pattern

Spend a fixed budget on the cheapest items first, when every item counts the same. Each price has a limited supply, so move to the next price when one runs out.

## Key insight

Every stock counts as one, so only its price matters. The stocks bought at the lowest prices are the cheapest set of that size. If the money left can't pay for one more, no other plan can have more.

## Questions that lead there

1. Show `question`. How many stocks can you buy on each day, and what does one cost?
2. If you could buy only one stock, which day would you choose? Why?
3. That day sells a few more. Would you buy them before going anywhere else?
4. Two things limit what you buy on one day. What are they?
5. Show `look-each-time` at its start. Which cells would you buy first? Now step through it.
6. In the third round, the day sells more than we buy. What stopped us?
7. Look at the table of rounds. What work is repeated? How many looks is that for 3,000 days?
8. Do the prices change while you buy? What could you do once, before you start?
9. After sorting, how do you still know how many stocks a day sells?
10. Show `sorted-walk`, then step through it. At the end, could any plan reach one more stock?
11. Show `day-order`, then step through it. Where did the money go too early?

## Traps

- **Buying as the days come.** Ask what a stock costs on the last day. Let them run `falling`.
- **Using the sorted position as the limit.** Ask which day the top row is, and how many it sells. Let them run `example-4`.
- **Using the list index as the limit.** The first day has index 0 but sells one stock. Let them run `all-equal`.
- **Forgetting the limit.** Ask how many stocks the first day sells. Let them run `cheap-day-trap`.
- **Skipping a day you can't buy whole.** Ask whether part of a day's stocks would fit. Let them run `falling`.
- **Checking each day against the full budget.** Ask how much is left after the first purchase. Let them run `example-2`.

## Prerequisites

- Sorting pairs by their first value.
- Whole-number division, to find how many items a sum of money buys.
- Taking the smaller of two numbers to stay inside a limit.
