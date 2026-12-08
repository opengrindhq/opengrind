## Pattern

Pick the cheapest choices first, one by one, because each one leaves the most room for the rest.

## Key insight

Each bag has a fixed cost to finish, its gap. Spending rocks on the cheapest open bag never hurts: if a plan fills a dearer bag but skips a cheaper one, swapping them fills the same number of bags and uses no more rocks. So the cheapest bags first gives the most bags.

## Questions that lead there

1. What does it cost, in rocks, to finish one bag?
2. Does the order the bags are listed in change the cost of finishing them?
3. If you spend rocks on an expensive bag, what can you no longer do with those rocks?
4. Suppose one gap is too big for the spare rocks. What can you say about every bigger gap?
5. Do you need to re-check the cheapest bag after each one you fill, or can you check them in one pass?
6. What is the answer when no bag can be finished?

## Traps

- **Taking bags in the order listed.** Ask: "What if the first bag listed is the most expensive?" Let them run `index-order-trap`.
- **Filling the largest gap first.** Ask: "Would you rather fill one big bag or two small ones?" Let them run `largest-first-trap`.
- **Stopping too early.** Ask whether a cheaper bag later in the list can still be filled after one that does not fit. Let them run `mixed-gaps`, where the cheap bags come after the expensive ones.

## Prerequisites

- Sorting by a computed key.
- Why a greedy choice can be checked by an exchange argument.
