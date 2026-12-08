## Pattern

One pass with a running minimum: the best answer ending at each position needs only one number from everything before it.

## Key insight

Once you fix the day you sell, the only thing that matters about the earlier days is their lowest price. And the lowest price before tomorrow is the lower of today's price and the lowest before today, so one number carries everything forward.

## Questions that lead there

1. What's the slow but certain way? How many pairs of days is that?
2. Suppose you already know the day you'll sell. Which earlier day do you buy on?
3. Do you need every earlier price for that, or just one fact about them?
4. When you move on to the next day, how does that fact change?
5. So what do you keep as you walk the days once?

## Traps

- **Subtracting the overall lowest from the overall highest.** Ask: "Can you sell before you buy?" Let them run `trap-highest-first`.
- **Buying at the overall lowest day.** The lowest price can come after the big rise. Let them run `trap-lowest-late`.
- **Selling at the overall highest day.** The highest price can come before any cheap day. Let them run `trap-highest-early`.
- **Adding every rise.** That's the many-trades version. Let them run `trap-every-rise`.
- **Starting the lowest price at 0.** Every profit then looks like the full price. Let them run `bug-lowest-starts-at-zero`.

## Prerequisites

- Walking an array once while keeping a running value.
- Telling apart "the best so far" and "the best ending here".
