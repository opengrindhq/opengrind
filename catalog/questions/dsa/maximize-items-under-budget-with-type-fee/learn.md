## Pattern

Greedy choice in cost order, run once for each answer to a yes-or-no decision.

## Key insight

The fee depends only on whether any type-1 item is taken. Settle that first. Then every item counts the same, and the k cheapest allowed items never cost more than any other k.

## Questions that lead there

1. Show `question`. Which items could you take for 10, and do you owe the fee?
2. How would you find the answer with no cleverness at all? Show `every-set`, then step through it.
3. How many sets does one more item add? What about 100,000 items?
4. If there were no fee at all, which items would you take, and why?
5. Now bring the fee back. What does the first type-1 item really cost? Show `fee-too-early`, then step through it.
6. Which three items would have been better there?
7. Suppose you have decided to pay no fee. Which items are allowed, and how much can you spend?
8. Suppose you have decided to pay it. Which items are allowed now, and how much is left for them?
9. Show `two-budgets`, then step through it. When a walk stops, why can no other group of that size fit?
10. What if the walk with the fee paid picks only type-0 items? Is its count still one you can use?

## Traps

- **Paying the fee when the first type-1 item comes up.** Ask: "What did that one item cost, with everything it brought?" Let them run `cheap-type-one-trap`.
- **Always paying the fee.** Ask: "Do you owe the fee if every item you take is type 0?" Let them run `always-pay-fee-trap`.
- **Charging the fee on every type-1 item.** Ask: "You take two type-1 items. How many fees is that?" Let them run `type1-only`.
- **Taking only type-1 items once the fee is paid.** Ask: "Does paying the fee stop you taking a type-0 item?" Let them run `mix-types-trap`.

## Prerequisites

- Sorting a list, and what it costs.
- Adding up a list while checking a limit.
