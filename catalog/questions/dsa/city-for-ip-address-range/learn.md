## Pattern

Turn each key into a number that keeps the order. Then use binary search over sorted ranges to find the one range that can hold it.

## Key insight

One more in a part of an address outweighs everything to its right, so one number can stand for the whole address. Ranges never overlap, so only the last range that starts at or before `ip` can hold it. Its end still has to be checked.

## Questions that lead there

1. Show `question`. Which range holds the address? What two comparisons did you make?
2. How would you compare two addresses in code? Show `as-text`, then step through it. Why is Ninetown refused?
3. What should we compare instead of characters? What makes the first part matter most?
4. How could four parts become one number with the same order? Show `to-number`, then step through it.
5. Why can the parts to the right never outweigh one more in this part?
6. With numbers, how do we check one range? Show `scan`, then step through it.
7. If the same table answered a million lookups, how many checks is that for 100,000 ranges?
8. Put the ranges in order of start. Which ranges could still hold the address? Why can't the earlier ones?
9. Which range would you check first, and what does each result rule out? Show `search`, then step through it.
10. The range we found starts before the address. Is that enough? Show `gap`, then step through it.
11. Is sorting worth it for a single lookup?

## Traps

- **Comparing as text.** Ask which comes first as text, `9.5.0.0` or `9.255.255.255`. Let them run `text-order-trap`.
- **Checking each part on its own.** They check whether every part lies between the same parts of the start and the end. Ask whether `1.2.4.0` lies between `1.2.3.250` and `1.2.4.5`. Let them run `octet-carry`.
- **Leaving out the last address.** Ask whether the end of a range belongs to it. Let them run `query-equals-end`.
- **Not checking the end.** Ask whether the range they found reaches the address. Let them run `gap-between-ranges`.
- **Nothing found.** Ask what the search has found when the address comes before every start. Let them run `one-below-start`.
- **A 32-bit number.** Ask what `128.0.0.1` becomes in a signed 32-bit integer. Let them run `whole-space`.

## Prerequisites

- Splitting a string and turning its pieces into numbers.
- Sorting a list by one field.
- Binary search on a sorted list.
