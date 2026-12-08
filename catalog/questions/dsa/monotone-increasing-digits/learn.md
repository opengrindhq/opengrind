## Pattern

When the best answer must be the largest one under a limit, look for the one place that breaks the rule and change the fewest digits needed to repair it.

## Key insight

The first drop is where the repair starts. Lowering the digit before it is the smallest change that fixes it. Filling everything after with 9s is the largest choice that still keeps the order. Lowering a digit can open a new drop one place earlier, so step back over those too.

## Questions that lead there

1. Where does the order of digits first break?
2. What is the smallest change that fixes that one break?
3. After you lower a digit, can it now sit above the digit before it?
4. Once the order holds, what is the biggest choice for the digits after the change?
5. Why can't the result go above `n`?

## Traps

- **Not stepping back.** Ask: "After you lower a digit, is it still no bigger than the one before it?" Let them run `no-step-back-trap`.
- **Keeping the digit before the drop.** Ask whether the result can be bigger than n. Let them run `forgot-decrement-trap`.

## Prerequisites

- Reading a number as its digits, and comparing neighbouring digits.
- Greedy reasoning: making the smallest change that fixes the first problem.
