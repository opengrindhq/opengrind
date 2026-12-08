## Pattern

Sort the items so the ones a budget can buy form a prefix, then answer each budget with one search.

## Key insight

Once the items are in price order, the best item for any budget is the best of the items up to some point. Remember the best so far as you go, and each budget needs only a search for where its prefix ends.

## Questions that lead there

1. Write the scan out loud. How many checks is that for 100,000 items and 100,000 budgets?
2. For one budget, which items are candidates? Could a candidate ever be the wrong one to keep?
3. If the items were in price order, which items would a budget allow? Would they be together?
4. As you walk the sorted items, what do you need to remember so you can answer any prefix?
5. How would you find the end of a budget's prefix without reading every item?

## Traps

- **Leaving out the exact price.** Ask whether an item that costs exactly the budget is affordable. Let them run `trap-strict-price`.
- **Taking the nearest item only.** Ask whether a cheaper item can be more beautiful. Let them run `trap-nearest-only`.

## Prerequisites

- Sorting a list of pairs.
- Binary search for the first or last position that meets a condition.
- Keeping a running maximum as you walk a list.
