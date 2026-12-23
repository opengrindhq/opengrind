## Pattern

State machine dynamic programming: keep one best total for each situation you can be in, and update them all once a day.

## Key insight

After a sale you can't buy the next day, so "sold today" and "free to buy" are different situations. Keep them apart, and each day needs only yesterday's three totals.

## Questions that lead there

1. Show `question`. If there were no cooldown, which rises would you take?
2. Try that rule here. Show `every-rise`, then step through it. Which purchase breaks the rule?
3. Say you own nothing this morning. What are all your choices today?
4. If you buy today and sell on day `j`, what is the first day you can buy again?
5. Which boxes must be filled before this one? Show `every-sale`, then step through it.
6. What does that cost for 5,000 prices?
7. Tonight, what do you need to know to list your choices for tomorrow? Show `situations` up to the three places.
8. Which moves join them in one day? Show the moves, then the forbidden one.
9. Two plans both end today at rest, one with more money. Do you need to remember both?
10. Show `day-by-day`, then step through it. On day 2, yesterday's sold total, 4, is the largest of yesterday's three. Why can't a purchase start from it?
11. On the last day, which of the three totals can be the answer?

## Traps

- **Buying right after a sale.** Let them run `quick-rebuy-trap`. Ask which situation that purchase started from.
- **Making the cooldown two days.** Let them run `two-day-trap`. Ask which day exactly is blocked.
- **Starting holding at zero.** Let them run `steady-rise`. Ask what a share bought on day 0 has cost by that evening.
- **Overwriting a total too early.** Ask which day's holding a sale uses, and which day's sold goes into rest.

## Prerequisites

- One pass over a list with a running best.
- Filling a row of answers where each one uses earlier answers.
