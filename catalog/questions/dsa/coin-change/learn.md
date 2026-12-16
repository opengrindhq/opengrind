## Pattern

Fewest steps to a target: a table over amounts, or a breadth-first search where each coin is one step.

## Key insight

The best way to pay an amount is one coin plus the best way to pay what's left, and that best way doesn't depend on how you got there. So each amount only needs solving once, and every amount depends only on smaller ones.

## Questions that lead there

Put up the question picture first: the coins and the amount.

1. Does taking the biggest coin first always work? Can you find coins where it doesn't?
2. If you can't trust one choice, what do you have to try for the first coin?
3. After the first coin, what problem is left?
4. Do different orders of coins reach the same remainder? What does that suggest?
5. In what order could you fill in answers so each is ready when needed?

## Traps

- **Biggest coin first.** Let them run `greedy-trap`.
- **Biggest-first search that stops at the first payment.** The first one found isn't the shortest. Let them run `backtracking-trap`.
- **Storing -1 for unreachable amounts.** -1 wins every minimum. Let them run `minus-one-trap`.
- **Calling an amount of 0 impossible.** It takes no coins. Let them run `zero-amount`.
- **Overflow.** With a coin of 2^31 - 1, `amount + coin` overflows 32 bits. Ask how they compare before adding.

## Prerequisites

- Recursion with a memo, and turning it into a table.
- Breadth-first search, for the shortest-path view.
