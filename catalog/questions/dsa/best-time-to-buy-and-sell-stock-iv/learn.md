## Pattern

State machine dynamic programming: walk the days once, and keep the best total for each place a plan can stand in.

## Key insight

Two plans with the same trades done, both holding a share or both holding nothing, have the same choices from then on. Only the richer one matters, so each place needs one number.

## Questions that lead there

1. Show `question`. With one trade, when would you buy and sell? What changes with two?
2. How would you find the best plan with no cleverness at all? Show `every-plan`, then step through it.
3. At the last step, what do the three orange boxes have in common? Can the poorer two ever win?
4. So what must you know about a plan at the end of a day, and what can you forget?
5. Show `places` with only the boxes. Which moves lead from one place to the next? Then show the moves.
6. What does a buy do to the total? What does a sale do?
7. Show `day-by-day` at the start. Why is holding a share before day 0 impossible, and not zero?
8. Step through it. On day 3, where does the money for the second share come from?
9. Which box is the answer, and why not a holding box?

## Traps

- **Ignoring the limit.** Adding up every rise counts too many trades. Ask: "How many trades did that make, and how many are allowed?" Let them run `single-trade-trap`.
- **Planning one trade too few.** Ask: "If k is 2, can you make two trades?" Let them run `two-trade-trap`.
- **A free first share.** If the holding totals start at zero, a sale earns the whole price. Ask: "With a single day, what can you earn?" Let them run `one-day`.
- **Taking the biggest daily rises.** Ask: "Buy at 1, hold through 3, sell at 6. How many trades is that?" Let them run `split-rise-trap`.

## Prerequisites

- Arrays and a single pass over them.
- Best Time to Buy and Sell Stock, with one trade.
- Filling a table from smaller answers to bigger ones.
