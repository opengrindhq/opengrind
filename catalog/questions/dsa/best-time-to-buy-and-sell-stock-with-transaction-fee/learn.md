## Pattern

Track the state you are in, not the trades you have made. On each day you either hold a share or you do not, and the best total for each state is all you need to carry forward.

## Key insight

For each day there are two best totals: the most cash with no share, and the best value with a share held. Buying moves cash into the held state. Selling moves the held state back to cash, and that is where the fee is paid. Since only the best total for each state matters, two numbers are enough, and the answer is the cash total at the end.

## Questions that lead there

1. How many trades can be open at once? What does that let you say about each day?
2. If you hold a share today, what could you have done yesterday?
3. When you sell, what do you pay, and at which step of your calculation?
4. If you keep only the best total for each state, what do you lose by throwing away the others?
5. At the last day, which of the two totals is the answer, and why not the other?

## Traps

- **Paying the fee twice.** Charging the fee on buy and on sell takes too much from every trade. Let them run `single-trade-trap`.
- **Counting every rise separately.** Two rises in a row can be one trade, and one fee is saved by merging them. Let them run `merged-rises-trap`.

## Prerequisites

- Running totals over a sequence.
- Choosing the best of two options at each step.
