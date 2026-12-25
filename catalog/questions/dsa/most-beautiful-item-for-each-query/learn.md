## Pattern

Sort by price, write down the best beauty so far, then binary search for how many items each budget can buy.

## Key insight

In price order, the items a budget can buy are always the first few. So the best beauty of the first few can be worked out once, and each budget only has to find how many.

## Questions that lead there

1. Show `question`. What can budget 5 buy, and which of those is the most beautiful?
2. How would you answer every budget with no cleverness at all? Show `read-all`, then step through it.
3. How many checks is that for 100,000 items and 100,000 budgets? Which ones are repeated?
4. What if the items were in price order? Show `price-order`, then step through it. Where do the blue items sit?
5. If a budget can buy one item, what do you know about every item before it?
6. So a budget is really just a count. For the first three items, what would you want written down already? Show `running-best`, then step through it.
7. The last item has beauty 3. Why is 12 written under it?
8. How do you find the count without reading every price? Show `count-search`, then step through it.
9. A tested item costs too much. Which counts does that rule out, and why?
10. What should happen when the count is 0?

## Traps

- **Leaving out the exact price.** Ask whether an item that costs exactly the budget can be bought. Let them run `trap-strict-price`.
- **Taking the last item's own beauty.** Ask whether a cheaper item can be more beautiful. Let them run `trap-nearest-only`.
- **Forgetting that a budget may buy nothing.** Ask what is read when the count is 0. Let them run `nothing-affordable`.
- **Trusting the order the items come in.** Ask what the search needs to be true of the prices. Let them run `unsorted-input`.

## Prerequisites

- Sorting a list of pairs.
- Halving a range to find where a condition stops holding.
- Keeping a running maximum as you walk a list.
