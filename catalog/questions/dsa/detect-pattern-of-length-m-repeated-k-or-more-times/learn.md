## Pattern

One walk along the list, comparing each value with the one a fixed distance ahead and counting equal pairs in a row.

## Key insight

Inside a repeat, every value equals the value `m` places ahead. So `k` copies of a block are exactly `m × (k - 1)` equal pairs in a row, and we never need to know the block.

## Questions that lead there

1. Show `question`. Can you find the block that appears three times? Where does it start?
2. With no cleverness, how would you check one start? How would you cover them all? Show `every-start`, then step through it.
3. Which positions does that look at more than once?
4. Show `copies` with only the three copies. Pick a value in the first copy. Where is the same value in the next copy? Now show the links.
5. Which values have no partner ahead? So how many equal pairs do `k` copies of `m` values give?
6. Now turn it round. If you see that many equal pairs in a row, what must the list hold there?
7. What should the count do when a pair differs? Why can't the earlier pairs still help? Show `slide`, then step through it.
8. What happens when `m × k` is more than the length of the list?

## Traps

- **Adding up equal pairs that are not in a row.** Ask: "What sits between those two pairs?" Let them run `trap-split-run`.
- **Waiting for m × k equal pairs.** That asks for one copy too many. Ask which copy has no next copy. Let them run `pair-twice`.
- **Asking for k - 1 equal pairs.** That forgets that a copy has m values. Let them run `two-copies-only`.
- **Comparing past the end.** The last m values have nothing m places ahead. Python and Java stop with an error there. Let them run `two-values-apart`.

## Prerequisites

- Arrays and a single pass over them.
- The remainder operator, for the first approach only.
