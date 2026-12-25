## Pattern

Keep the items that are still waiting for a discount on a stack, and let each new price settle the ones it can.

## Key insight

An item still waiting has met only higher prices so far. So the waiting prices rise from oldest to newest, and the newest is the highest. A new price checks the newest first and stops at the first item that costs less than it.

## Questions that lead there

1. Show `question`. What is taken off item 0, and how did you find it?
2. Which later item gives item 3 its discount? Why not item 4, right beside it?
3. What is the simplest way to do this for every item? Show `scan-each-item`, then step through it.
4. If prices only rise, how many looks is that for 500 items? For a million?
5. Turn it round. When item 5 arrives, which earlier items can it settle?
6. Items 2, 3 and 4 are all waiting just before that. Could item 4 cost less than item 3? Why not?
7. So which waiting item should a new price check first, and when can it stop? Show `waiting-items`, then step through it.
8. Item 2 costs the same as item 1. What should happen?
9. How many times can one item go on the stack, and come off? Show `skipped-looks`, and ask why each cross is safe.
10. Which items are on the stack at the end, and what do they cost?

## Traps

- **Checking only the next item.** Ask what happens when the discount is further along. Let them run `skips-bigger`.
- **Skipping equal prices.** Ask: "Does an item with the same price count?" Let them run `all-equal`.
- **Taking the lowest later price.** Ask which comes first, the first price that is low enough or the lowest one. Let them run `example-2`.
- **Calling it quadratic.** There is a loop inside a loop. Ask how many items can come off the stack in the whole run.

## Prerequisites

- Using a stack: push, pop and look at the top.
- Walking a list while keeping something from earlier items.
