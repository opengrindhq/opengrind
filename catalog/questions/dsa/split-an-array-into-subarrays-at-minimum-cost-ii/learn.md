## Pattern

A fixed-length sliding window that needs the sum of its cheapest values, kept in a Fenwick tree over the cost order.

## Key insight

All the starts after the first one fit in one window of `dist + 1` positions, and any `k - 1` positions in such a window are allowed. So each window's best is its cheapest `k - 1` costs. A slide changes one cost at each end, so nothing has to be sorted again.

## Questions that lead there

1. Show `question`. Which cost do we pay whatever we do? Which starts does `dist` tie together?
2. The second piece starts at some position. How far to the right can the last piece start? So how many positions are there to choose from?
3. Pick any `k - 1` positions from that window. Can they break the rule?
4. So which ones do you want? Show `sort-every-window`, then step through it.
5. How much sorting is that for 100,000 costs and a `dist` of 50,000?
6. When the window moves one step, how many costs change?
7. Suppose every cost had a fixed place in one sorted order. What would a slide change then? Show `slide`, then step through it.
8. Reading from the left until you have `k - 1` costs is slow. What could you store for a group of places? Show `blocks`.
9. When one cost enters the window, which blocks change?
10. You need two costs, and a block holds three. Where is the second one? Show `walk-down`, then step through it.
11. What does one slide cost now? Does that depend on `k`?

## Traps

- **A window that is one short.** Ask: "Two starts are exactly dist apart. How many positions is that, counting both?" Let them run `one-short-trap`.
- **Taking the cheapest costs of the whole list.** Ask how far apart those positions are. Let them run `example-3`.
- **Taking k costs from the window.** Ask: "Who already paid for the first piece?" Let them run `example-1`.
- **Letting the window include position 0.** The first piece already starts there. Let them run `example-3`.
- **Stopping one window early.** Ask: "Can a piece start at the last position?" Let them run `cheap-end-pair`.
- **Forgetting to take out the cost that leaves.** Ask: "The window moved past the 3. Is it still blue?" Let them run `example-4`.
- **Skipping a block that fits exactly.** Ask: "We need two, and the block holds two. Is either of them one too many?" Let them run `example-1`.
- **A 32-bit total.** Ask how large three costs of a billion get. Let them run `four-huge-equal`.

## Prerequisites

- A fixed-length window: one value comes in, one goes out.
- Sorting positions by their value.
- Powers of two, for the sizes of the blocks.
