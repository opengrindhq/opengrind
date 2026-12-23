## Pattern

A running total from the front of the list, and a map from each total to the first position where it came up.

## Key insight

A run's sum is the running total at its end minus the running total just before its start. So the longest run that ends here and sums to `k` starts right after the first position where the total was the current total minus `k`.

## Questions that lead there

1. Show `question`. Can you find a run that adds up to 4? Is there a longer one?
2. How would you find the longest with no cleverness? Show `every-run`, then step through it.
3. How many runs is that for 200,000 values?
4. In that picture, one row reached 5, then moved away from it. What kind of value makes that happen?
5. Keep one total from the front of -2, 7, -7, 5. What is it after each value?
6. The total at the end is 3, and before the 7 it was -2. What does the run 7, -7, 5 sum to?
7. So if the total now is 3 and `k` is 5, what must the total have been before a run that works?
8. That total came up twice. Which of its positions gives the longer run?
9. How could you know that position without looking back? Show `first-totals`, then step through it.
10. Why does the table start with total 0 at position -1?
11. Would a sliding window work instead? Show `window`, then step through it.

## Traps

- **Using a sliding window.** Ask: "What happens to the sum when you drop a negative value?" Let them run `dip-then-back`, then show the sliding window picture and step through it.
- **Keeping the latest position.** Ask which position gives the longer run. Let them run `repeat-after-first`.
- **Leaving out the empty start.** Ask what the run in `single-match` needs to find in the table.
- **Length off by one.** The stored position is just before the run, so the length is a plain difference. Let them check it on `example-1`.

## Prerequisites

- Arrays and a single pass over them.
- A hash map from a key to a position.
