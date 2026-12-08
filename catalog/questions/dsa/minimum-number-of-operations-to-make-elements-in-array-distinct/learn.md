## Pattern

Read from the end of the array, keep the longest tail that has no repeats, then turn the number of elements before it into whole steps.

## Key insight

Removing from the front only matters up to the last place a repeat sits. Everything in the longest repeat-free tail can stay, so the answer depends only on where that tail starts. Each step removes three, so round the count up.

## Questions that lead there

1. After some steps, which elements are still in the array? Can you name them by position?
2. Which repeats must be removed for the array to be distinct? Which ones can you ignore?
3. If you read from the right, where do you have to stop?
4. Once you know the first element that must stay, how many steps does it take to get past everything before it?

## Traps

- **Stopping at the first repeat.** Ask what is left after removing up to that point. Let them run `early-then-late`.
- **Rounding the count down.** Ask how many steps two leftover elements need. Let them run `short-tail`.
- **Counting every extra copy.** Ask whether a step can remove only the extra copies, or must it take everything in front of them. Let them run `paired-runs`.

## Prerequisites

- Sets and checking whether a value has been seen.
- Integer division, and rounding up with it.
