## Pattern

Sliding window: keep the longest stretch that still fits as its right end moves along the string.

## Key insight

Adding characters never lowers the count of normal ones. So when a new normal character makes one too many, every start up to the oldest normal one in the window is finished. The left end moves just past it and never comes back.

## Questions that lead there

1. Show `question`. Pick any stretch. What decides whether it is allowed? Do the letters matter?
2. How would you find the longest with no cleverness? Show `every-start`, then step through it.
3. The walk from 0 stops at the third normal character. Why is there no need to look at longer stretches from 0?
4. Which characters do the later walks count again?
5. Now a stretch has one normal character too many. Which end can fix it, and how far must it move? Show `window`, then step through it.
6. In the last step, the left end passes a special character. What happens to the count?
7. Could the left end ever need to go back?
8. When the window fits again, why is it the longest stretch that ends here?
9. What is the window when `k` is 0 and the new character is normal? Show `none-allowed`.
10. There is a loop inside a loop. How many moves does each end make in total?

## Traps

- **Starting again after the character that broke the window.** Ask: "Could the best stretch begin before that character?" Let them run `restart-trap`.
- **Counting the special characters.** Ask: "Which kind does the limit apply to?" Let them run `inverted-trap`.
- **Lowering the count for every character dropped.** Ask: "The left end just passed a special character. What changes?" Let them run `alternating-k1`.
- **Recording the length too early.** Ask: "Does the window fit at the moment you measure it?" Let them run `one-normal-k-zero`.

## Prerequisites

- Walking a string with two indices.
- Counting matching items while moving through a list.
