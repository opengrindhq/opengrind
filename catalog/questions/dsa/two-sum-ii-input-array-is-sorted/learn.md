## Pattern

Two pointers from opposite ends of a sorted list, where each sum safely throws one value away.

## Key insight

Add the smallest and the largest value still in play. If the sum is too big, the largest is too big with every partner left. If it is too small, the smallest is too small with every partner left. Either way, one value is finished.

## Questions that lead there

1. Show `question`. Which two positions work here, and what do we return for them?
2. How would you find the pair with no cleverness at all? Show `every-pair`, then step through it.
3. How many pairs is that for 30,000 values? What does one wrong sum rule out?
4. The 1 needs a 9. How does the sorted order help you look for it? Show `partner-search`, then step through it.
5. After a search fails for 1, what does the search for 3 remember of it?
6. Now add the first and the last value. The sum is 11, too big. Can 10 pair with anything else in the list?
7. So what can you do with 10? What would you do if the sum were too small?
8. Show `walk-in`, then step through it. At each step, which pairs does one sum cross out?
9. Why can the answer's own two values never be dropped?

## Traps

- **Checking every pair.** Ask how many pairs 30,000 values make. Let them run `tail-pair-one`.
- **Stopping the partner search one short.** Ask which positions the search can reach. Let them run `last-is-partner`.
- **Using one position twice.** Ask what a search of the whole list finds when a value is its own partner. Let them run `equal-values`.
- **Skipping equal values.** Ask whether two equal values at different positions can pair. Let them run `duplicates-in-middle`.
- **Returning positions counted from 0.** Ask what position the first value has in this task. Let them run `two-items`.

## Prerequisites

- Sorted lists, and what a larger or smaller value does to a sum.
- Binary search, for the second approach only.
- Turning a 0-based index into a 1-based position.
