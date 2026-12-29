## Pattern

Union-find over a sorted list, used to skip what is already taken. Each taken slot links to an earlier one, and a search follows the links to the nearest free slot.

## Key insight

A sold ticket never comes back. So once a search has passed it, later searches can jump over it for good.

## Questions that lead there

1. Show `question`. What does the first customer, with budget 6, buy? What can the next one buy?
2. How would you serve each customer with no cleverness at all? Show `scan`, then step through it.
3. How many looks could that be for 100,000 tickets and 100,000 customers?
4. What could you do to the prices once, before anyone arrives, so that a budget is easier to look up?
5. In sorted order, which tickets fit a budget of 9? Which one do you want?
6. That ticket is already sold. Where is the next best one?
7. Walking back one ticket at a time works. When does it get slow?
8. Can a sold ticket ever go back on sale? So what could it remember for the next search? Show `skip-links`, then step through it.
9. What should happen when every ticket within budget is sold? What is slot 0 for?
10. If tickets sell from the cheapest up, how long can the chain of links get? Show `shorter-walk`, then step through it.

## Traps

- **Never marking a ticket as sold.** Ask: "Who owns that ticket now?" Let them run `one-ticket-two-buyers`.
- **Following only one link.** The ticket one link down may be sold too. Let them run `sold-out-chain`.
- **Leaving out a price equal to the budget.** Ask whether a customer with budget 2 can buy a ticket at 2. Let them run `example-2`.
- **Taking the first ticket that fits.** The customer wants the most expensive one within budget. Let them run `best-at-ends`.
- **Sorting the budgets as well.** Customers are served in arrival order, and that decides who gets what. Let them run `chain-of-budgets`.
- **No answer for an empty search.** Ask what the code does when nothing fits. Let them run `example-3`.

## Prerequisites

- Sorting, and binary search for the last value at most a target.
- Arrays that hold positions of other places in the same array.
