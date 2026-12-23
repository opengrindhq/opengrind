## Pattern

Sliding window: keep the longest run that fits as its right end moves along the list, and count by its width.

## Key insight

Every value is at least 1, so a run's product never gets smaller as the run grows. When the window's product reaches `k`, its first start is finished for good. When the product is below `k`, every start inside the window gives a run that counts, so each right end adds the window's width.

## Questions that lead there

1. Show `question`. Which runs of this list have a product below `k`?
2. How would you count them with no cleverness? Show `every-start`, then step through it.
3. The walk from 0 stops at box 3. Why is there no need to look at longer runs from 0?
4. What list would make that early stop useless?
5. The walk from 1 multiplies 2, 4 and 3 again. What do we already know from the walk before it?
6. A new value has made the window's product too big. Which end can fix it, and how do you update the product? Show `window`, then step through it.
7. The window fits again. How many runs that count end at `right`, and why every one of them?
8. Could `left` ever need to go back?
9. What happens when one value alone is equal to `k`? Show `equal-to-k`, then step through it.
10. There is a loop inside a loop. How many moves does each end make in total?

## Traps

- **Counting a product equal to k.** Ask: "Is 2 below 2?" Let them run `exact-product-trap`.
- **Adding one for each right end.** Ask: "How many runs end at the second value?" Let them run `ones-count-trap`.
- **Forgetting that k can be 0 or 1.** Ask: "What is the product of an empty window, and when does your inner loop stop?" Let them run `zero-limit-k`.

## Prerequisites

- Walking a list with two indices.
- Keeping a running product: multiply a value in, divide it out.
