## Pattern

Put one array in order, then use binary search to find where each value of the other falls in it. The entry on each side settles the value.

## Key insight

A value is clear when its nearest entry is more than `d` away. With `arr2` in order, the nearest entry is either the first one at or above the value or the one just below it. Every other entry is behind one of those two, so it is no nearer.

## Questions that lead there

1. Show `question`. Is 6 more than 1 away from both entries? Is 3?
2. How would you count the clear values with no cleverness at all? Show `every-pair`, then step through it.
3. The gap from 3 to 2 is 1. Why is there no need to measure from 3 to 9?
4. How many gaps is that at worst for 500 values and 500 entries? Is that too slow here?
5. For one value, which single entry decides whether it is clear?
6. Say the value is 10, with entries at 1 and 9. Could the one at 1 ever be nearer?
7. So if the entries stand in order, which ones are worth measuring? Show `each-side`, then step through it.
8. What happens to a value below every entry, or above them all? Step back to 3 and 9 in `each-side`.
9. What if we measured only the entry above each value? Show `one-side`, then step through it.
10. How do we find the first entry at or above a value without walking past every entry?

## Traps

- **Accepting a gap of exactly d.** Ask whether "more than 3" includes 3. Let them run `distance-exactly-d`.
- **Looking only at the entry above.** Ask what stands on the other side of the value. Let them run `nearest-below`.
- **Judging by the first entry alone.** Ask whether a later entry could be nearer. Let them run `typical-mid`.
- **Counting equal values once.** Each position counts on its own. Let them run `duplicates-both-count`.
- **Reading past the end.** Ask where the first entry at or above 7 would sit when the only entry is 4, and what is stored there. Let them run `example-2`.

## Prerequisites

- The gap between two numbers, as an absolute difference.
- "More than" against "at least".
- Sorting an array, and what it costs.
