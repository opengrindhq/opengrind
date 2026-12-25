## Scan the items for each budget

Every budget needs its own answer, and the items come in no order. So one look can't tell which items a budget can buy.

The simplest way is to read them all. For each budget, skip the items that cost too much and keep the highest beauty among the rest.

The picture below does this for the first example, one budget at a time. Each budget has a row, and the items it can't buy are crossed out.

<figure data-figure="read-all"></figure>

This is correct, because no item is skipped. But with 100,000 items and 100,000 budgets it makes 10 billion checks. For `n` items and `q` budgets that is O(n × q) time. Beyond the answer it needs O(1) space.

The waste is easy to see in the grid. Budget 9 can buy everything budget 5 could, yet it reads those items again.

## Sort by price, keep a running best, and search

Sort the items from cheapest to dearest. If a budget can buy one item, it can buy every item before it, because those cost no more.

The picture below draws the same grid with the columns in price order. Watch where the blue items sit.

<figure data-figure="price-order"></figure>

The items a budget can buy are always the first few. So a budget needs only two facts: how many items it can buy, and the best beauty among that many.

### The best beauty of the first few

We can work this out once, before any budget. Walk the items in price order and write down the best beauty so far at each one.

<figure data-figure="running-best"></figure>

The last item shows why. It costs the most, but its beauty is only 3. A budget of 9 can still buy the item with beauty 12, so 12 is written there.

### How many items a budget can buy

With `n` items, the count is somewhere from 0 to `n`. Test an item that splits those counts about in half.

- If its price is within the budget, that item and all before it fit. The count is at least that many.
- If its price is over the budget, that item and all after it are out. The count is smaller.

Either way, about half the counts are gone. Repeating this until one is left is called binary search. In the code, `lo` and `hi` are the smallest and largest counts still possible.

The picture below runs it for each budget. When one count is left, the answer is the best so far under it.

<figure data-figure="count-search"></figure>

### Why it's correct

A count is crossed out only when a price proves it wrong. So the true count is always between `lo` and `hi`. When they meet, it is the only one left.

Items with the same price need no special care. They all fit a budget or none do, so the search never stops between them.

### Three traps

**A price equal to the budget.** It counts, so the test is `<=`, not `<`. On `trap-strict-price`, `<` gives 0 for budget 2 instead of 5.

**Reading the last item's own beauty.** A cheaper item may be more beautiful. On `trap-nearest-only`, the last item bought has beauty 1, but the answer is 5.

**A budget that buys nothing.** The count is 0, so there is no best to read, and the answer is 0. The test `nothing-affordable` checks this.

### Cost

Sorting takes O(n log n) time. Each of the `q` searches takes O(log n), which is at most 17 looks for 100,000 items. The total is O((n + q) log n) time. The best beauties take O(n) space.
