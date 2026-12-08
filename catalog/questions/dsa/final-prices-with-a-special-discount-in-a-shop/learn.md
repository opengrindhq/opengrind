## Pattern

Settle each waiting item the moment a later value answers it, using a stack of items still waiting.

## Key insight

When a new price comes in, every waiting item priced at or above it has just found its discount. The waiting items can be kept in a stack, so each one is pushed once and popped once.

## Questions that lead there

1. For one item, how would you find its discount by looking forward?
2. If you do that for every item, how much work is that for 500 items?
3. Once a new price answers a waiting item, does that item need to wait any longer?
4. Which waiting item is the one most likely to be answered next?

## Traps

- **Only the next item.** Ask what happens when the cheaper item is not right after it. Let them run `skips-bigger`.
- **Equal prices.** Ask whether an item with the same price counts as a discount. Let them run `all-equal`.

## Prerequisites

- Looping over a list and reading ahead in it.
- Using a list as a stack, with push and pop at the end.
