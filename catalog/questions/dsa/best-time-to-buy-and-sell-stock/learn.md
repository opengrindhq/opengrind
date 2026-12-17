## Pattern

One pass with a running minimum: the best trade that sells today needs only one number from all the days before it.

## Key insight

Once you fix the day you sell, only the cheapest earlier day matters. Tomorrow's cheapest earlier price is the lower of today's price and the one you already have. So one number carries everything forward.

## Questions that lead there

1. Show `question`. The lowest price here is 2 and the highest is 9. Why isn't the answer 7?
2. What's the slow but certain way? Show `every-trade`, then step through it: each step fills one row of the grid. How many trades is that for 100,000 days?
3. Suppose you already know the day you'll sell. Which earlier day do you buy on? Show `fixed-sale` up to the sale and the days before it, and let them answer before the crosses.
4. So how much do you need to know about the earlier days?
5. When you move on a day, how does that number change? Show `cheapest-table` and step through the filling. Do you ever look more than one box back?
6. Keep stepping into the sales. Once a box has been used, is it needed again?
7. So what do you keep as you walk the days once? Show `one-pass`, then step through it. Why can the rows above be crossed out when the line drops?
8. The line drops on day 3, after a trade worth 2 was found. What must happen to the best so far?
9. What if the price falls every day? Let them answer, then show `only-falls` and step through it.
10. If there's time: what does holding the share from one day to the next earn? Show `best-run`, then step through it. When is it right to start the run again?

## Traps

- **Subtracting the lowest price from the highest.** Ask: "Can you sell before you buy?" Let them run `trap-highest-first`.
- **Buying on the cheapest day of all.** It can come after the big rise. Let them run `trap-lowest-late`.
- **Selling on the dearest day of all.** It can come before any cheap day. Let them run `trap-highest-early`.
- **Adding up every rise.** That answers the question where you may trade many times. Let them run `trap-every-rise`.
- **Starting the lowest price at 0.** Every sale then seems to earn its full price. Let them run `bug-lowest-starts-at-zero`.
- **Resetting the best at a new low.** The best trade so far still counts. Let them run `bug-new-low-after-best`.

## Prerequisites

- Walking an array once while keeping a running value.
- Telling apart "the best so far" and "the best if we sell today".
