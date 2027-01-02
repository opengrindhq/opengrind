## Try every set of items

What a type-1 item costs depends on what else you take. The first one brings the fee. Every later one doesn't. So you can't put one price on each item and compare.

The direct way is to try every set of items. Add up its costs, and add the fee once if the set holds a type-1 item. Keep the largest count that fits the budget.

The picture below does this for three items. Each step fills one row.

<figure data-figure="every-set"></figure>

It is correct, because no set is skipped. But `n` items make 2ⁿ sets, and adding one up takes up to `n` steps. That is O(2ⁿ · n) time, far too slow for 100,000 items. The set being added up takes O(n) space.

## Cheapest first, without the fee and with it

Every item adds one to the count, whatever it costs. So low costs are the ones to take. That suggests one walk from the lowest cost up, paying the fee when the first type-1 item comes up.

The picture below runs that idea. Watch the coins at the first step.

<figure data-figure="fee-too-early"></figure>

The first item looked like the cheapest, but it cost 6 with its fee. The walk ends with 2 items, and 3 were possible.

The fee is one yes-or-no decision, so settle it before choosing any item. There are only two cases:

- **No fee.** Only type-0 items are allowed, with the whole budget.
- **Fee paid.** Any item is allowed, with `budget - fee` to spend.

Inside each case, an item's cost is all that matters. So sort the allowed items and take them from the lowest cost up. The picture below runs both cases on example 4. Watch the orange coins, which the fee takes before any item is bought.

<figure data-figure="two-budgets"></figure>

Without the fee, 2 items fit. With it, 3 do. Return the larger. Taking the best next item each time, and never undoing it, is called a **greedy** algorithm.

### Why nothing is missed

Take any set that fits. If it has no type-1 item, it belongs to the first case. If it has one, its costs fit in `budget - fee`, so it belongs to the second.

In either case, the `k` cheapest allowed items cost no more than any other `k`. When they don't fit, no group of `k` does.

The second count may turn out to hold only type-0 items. That is still a set you can select. It costs even less than we charged for it, so the count is safe to use.

### The traps

- **Always paying the fee.** Four type-0 items cost 1 each, with budget 4 and fee 1. All 4 fit, but taking the fee off first leaves room for 3.
- **Charging the fee on every type-1 item.** With `costs = [5, 6, 7]`, all type 1, budget 20 and fee 2, all 3 items fit for 20. Adding 2 to each cost finds only 2.
- **Dropping the type-0 items once the fee is paid.** They are still allowed. With `costs = [3, 2, 4]`, types `[0, 1, 1]`, budget 7 and fee 2, the best pair is the 3 and the 2. Type-1 items alone give 1.
- **A fee above the budget.** The second case is then impossible, and its count is 0.

### Cost

Sorting the items takes O(n log n) time, and the two walks after it take O(n). The two sorted lists take O(n) space.
