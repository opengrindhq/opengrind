## Pattern

Two walks over the list, one from each end, each asking a set whether the value was already passed.

## Key insight

Walking from the right, the values already passed are exactly the ones after the current position. Keep them in a set, and one lookup fills a flag of the first string. A walk from the left does the same for the second string.

## Questions that lead there

1. Show `question`. Why is the first 4 a 1 in one string and a 0 in the other?
2. How would you fill both flags for one position with no cleverness at all?
3. Show `both-scans`, then step through it. Which values cost the most comparisons, and why?
4. How many comparisons is that for 100,000 values that all differ?
5. Take the first string only. If you walk from the right end, what do you know about the values you have passed?
6. What could you keep, so that you never look at those values again?
7. Show `from-the-right`, then step through it. When a lookup finds nothing, what does it settle?
8. Should you add the current value before or after you ask the set?
9. What has to change for the second string? Show `from-the-left`, then step through it.

## Traps

- **Adding before asking.** Ask: "What does the set say about a value that was just added?" Let them run `example-3`.
- **Keeping the set between the walks.** Ask: "What is in the set when the second walk starts?" Let them run `no-repeats`.
- **Counting copies in the whole list.** Ask: "The count is 2. Which side is the other copy on?" Let them run `alternating`.
- **Appending flags while walking from the right.** Ask: "Which position's flag did you write first?" Let them run `mixed-repeats`.

## Prerequisites

- Lists, and walking one from either end.
- Sets: adding a value, and asking whether a value is in it.
