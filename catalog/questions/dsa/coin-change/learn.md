## Pattern

Fewest steps to a target. Solve each smaller amount once, or search outward where each coin is one step.

## Key insight

The fewest coins for an amount is one plus the fewest for what's left after one coin. It doesn't matter how you got to what's left, so each amount needs solving only once.

## Questions that lead there

1. Does taking the biggest coin first always work? Can you find coins where it doesn't?
2. If no single coin is safe, what do you have to try for the first coin?
3. After the first coin, what question is left?
4. Show `tries` and step through it. At each step, what does the amount left take, and what does this coin add? Which amount is worked out twice? What does that suggest?
5. Show `memo` and step through it. At each step, what does the box for what is left say, and what does this coin add? What happens when 2 is left for the second time, and why is that safe?
6. Show `order` and step through it. Which boxes does each new box read? Why are they always final by then? Why does a box that can't be paid never win?
7. Show `levels` and step through it. What does each row hold once it is finished? Why can we skip an amount that comes up again? Why is the first row that reaches nothing left already the fewest coins?

## Traps

- **Biggest coin first.** Let them run `greedy-trap`.
- **Biggest-first search that stops at the first payment.** The first one found isn't the fewest. Let them run `backtracking-trap`.
- **Storing -1 for unreachable amounts.** -1 wins every minimum. Let them run `minus-one-trap`.
- **Calling an amount of 0 impossible.** It takes no coins. Let them run `zero-amount`.
- **Overflow.** With a coin of 2^31 - 1, `total + coin` overflows 32 bits. Let them run `limits-coin-and-amount` and ask how they compare before adding.

## Prerequisites

- Recursion, and remembering answers in a memo.
- Filling a list from left to right using earlier entries.
- Breadth-first search, for the level-by-level view.
