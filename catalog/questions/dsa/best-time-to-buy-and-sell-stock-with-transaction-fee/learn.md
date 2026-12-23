## Pattern

Dynamic programming over a state machine: follow the state you are in each evening, not the trades you have made.

## Key insight

Two plans that end a day in the same state have the same choices left, so only the richer one matters. There are two states, no share and one share, so two totals are enough. The fee is paid in one place, the sale.

## Questions that lead there

1. Show `question`. With no fee at all, how would you make the most money?
2. Does taking every rise still work with a fee? Show `every-rise`, then step through it.
3. The price dips by 1 and the fee is 2. Is it better to hold, or to sell and buy back?
4. It is the evening, and two plans both have no share. One has 4 and the other has 2. Can the second ever catch up?
5. How many different states can a plan be in each evening?
6. You have no share tonight. What are the two ways that could have happened today? And if you have one share?
7. In which of those moves is the fee paid? Show `fill`, then step through it.
8. On day 1 the table sells. How can day 3 still use the first share?
9. On the last day, which total is the answer, and why not the other?
10. Which old boxes does a new day read? Show `totals`, then step through it.

## Traps

- **Taking every rise.** Two rises in a row, or with a small dip between, can be one trade with one fee. Let them run `merged-rises-trap`.
- **Paying the fee twice.** Charging it at the buy and at the sale takes too much from every trade. Let them run `single-trade-trap`.
- **Starting holding at zero.** That makes the first share free. Let them run `example-1`, where the answer is 0.

## Prerequisites

- Running totals over a list.
- Choosing the better of two options at each step.
