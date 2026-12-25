## Scan forward from each item

An item's discount may sit right beside it, or many items later. Or there may be none. From one price alone we can't tell how far to look.

The simplest way is to go and look. For each item, check the later prices in order. Stop at the first one that is no higher, and take it off. If the row ends first, nothing is taken off.

The picture below does this on the fourth example. Its grid has a cell for every look an item could take. Each step fills one row, and stops at the look that finds the discount.

<figure data-figure="scan-each-item"></figure>

This is correct, because it applies the rule exactly as it is written. But look at row 2. Item 2 looks at every price after it and finds nothing. Then items 3 and 4 look at the same prices again.

When prices only rise, no item finds a discount, and every item looks to the end of the row. For 500 items that is about 125,000 looks, so this passes here. For a million items it would be about 500 billion. The time is O(n²). Beyond the answer list, it stores only a few numbers, so the extra space is O(1).

## Keep the waiting items on a stack

Turn the question round. Don't ask each item to look ahead. Let each new price settle the earlier items that are still waiting for a discount.

Which ones does it settle? **If an item is still waiting, every price after it so far was higher than its own. So the waiting prices rise from oldest to newest, and the newest is always the highest.**

So a new price is compared with the newest waiting item first. If the new price is no higher, that item has found its discount, and we check the next one. If the new price is higher, it is higher than all the older ones too, and we stop. Then the new item starts to wait.

We only add and remove at the newest end, so the waiting items are a stack. Its prices always rise from bottom to top, so it is called a monotonic stack. We store item numbers, because we need to know which final price to write.

In the picture below, orange is the part taken off a price, and green is what is left to pay. Watch item 5 settle two items, one after the other, and stop at item 2.

<figure data-figure="waiting-items"></figure>

### Why nothing is missed

An item comes off at the first price that is no higher than its own. Any earlier one would have taken it off already. An item left at the end never met such a price, so it costs its full price.

The last picture runs the same code beside the grid of looks. A pair is crossed out for one of two reasons. Its row's item already has a discount, or an item nearer the top already cost less than the new price.

<figure data-figure="skipped-looks"></figure>

Two slips break this:

- **Leaving equal prices waiting.** Writing `>` in place of `>=` skips a discount of the same price. On `[4, 4, 4, 4]` it returns `[4, 4, 4, 4]`. The right answer is `[0, 0, 0, 4]`.
- **Checking only the next item.** On `[10, 20, 30, 5]`, item 0 would keep its price of 10. Its discount is 3 places away, and it should cost 5.

### Cost

One price may settle many items, so the loop inside a loop looks slow. But each item goes on the stack once and comes off at most once. Each new price also makes at most one comparison that settles nothing. So the whole run is O(n) time.

If the prices only rise, every item stays on the stack, so it is O(n) space.
