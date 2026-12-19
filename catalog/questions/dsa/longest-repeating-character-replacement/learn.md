## Pattern

A sliding window that never shrinks. It grows on the right while it fits, and slides one place when it doesn't, so its length is always the best found so far.

## Key insight

A piece that fits still fits with a letter cut off its end. So each new letter can raise the best length by one at most, and only one piece needs a test: the window plus that letter. A piece needs its length minus the count of its most common letter in changes. The count kept for that, `top`, may be left over from an earlier window: the window can only grow when a letter beats it, and that count is real.

## Questions that lead there

1. Show `question`. Which piece of `AABCBBB` can become one letter with a single change? Which letter should the change go to?
2. For any piece, how many changes does it need? Say it with its length and the count of its most common letter.
3. From one start, once a piece needs too many changes, can a longer piece from the same start fit? Show `every-start` and step through it. Why is the rest of row 0 crossed out with no count?
4. How much work is that on 100,000 letters? In `every-start`, which letters do the walks from 3 to 6 count again?
5. If a piece fits, does it still fit with its last letter cut off? So how much longer than the best so far can a fitting piece ending at the next letter be?
6. Show `window` and step through it. Before each step, ask which one piece gets tested, and whether the window will grow or slide. Why are the longer pieces in each column crossed out, and the shorter ones grey?
7. At the step where the window becomes `ABC`, no letter fills two places, but `top` is still 2. Can that make the window grow when it shouldn't? What has to happen for it to grow?
8. How far can `left` and `right` each travel? What does that make the total work?

## Traps

- **Taking the count of the letter just added as the most common.** Ask whether the most common letter is always the newest one. Let them run `duplicates-mix`.
- **Leaving the count of a letter that left the window.** Ask what the count of the dropped letter should be after the window slides. Let them run `letter-returns`.
- **Shrinking the window when it is exactly at the budget.** Ask whether a piece that needs exactly k changes fits. Let them run `zero-budget-run`.

## Prerequisites

- Counting letters with an array of 26 slots.
- Moving two indices along a string.
