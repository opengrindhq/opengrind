## Pattern

Sort, then take from both ends in two separate passes, one for each answer.

## Key insight

Each purchase pays for one candy and takes a block of free ones. For the minimum, pay for the cheapest candy left and let the most expensive ones go free. For the maximum, do the reverse. Each choice is the best one for that purchase, so the two passes give the answers.

## Questions that lead there

1. If you could choose freely, which candy would you pay for first to spend as little as possible?
2. Which candies should that purchase take free? The cheap ones or the expensive ones?
3. What happens to the last purchase when fewer than k candies remain?
4. Once you have the pattern for the minimum, what changes for the maximum?
5. Does the position of a candy in the list matter? What would you do to the list before reading it?

## Traps

- **Keeping the input order.** Ask: does it matter which candy comes first in the list? Let them run `unsorted-trap`.
- **Stopping when fewer than k plus one candies remain.** Ask what the rule says about the last few candies. Let them run `leftover-trap`.
- **Taking the cheap candies free for the minimum.** Ask which candies you would rather have free. Let them run `example-1`.

## Prerequisites

- Sorting an array and reading it from both ends.
- Handling the last, shorter group in a loop.
