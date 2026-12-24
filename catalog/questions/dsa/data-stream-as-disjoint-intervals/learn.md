## Pattern

Keep the answer up to date as numbers arrive. The ranges stay in order, so a search finds the only two a new number can touch.

## Key insight

A new number can touch only the number just before it and the number just after it. So it can change at most two ranges: the nearest one below and the nearest one above. If the ranges stay in order, those two sit side by side.

## Questions that lead there

1. Show `question`. What does the 3 change between the first read and the second?
2. If you had all the numbers in sorted order, how would you see where one range ends and the next begins?
3. So what is the simplest class that works? Show `sort-each-read`, then step through it.
4. The second read had one new number. How much of the first read's work did it do again?
5. Suppose you keep the ranges between calls. A number arrives. Which ranges can it change, and why no others?
6. The ranges are in order. How do you find the last one that starts at or before the new number, without looking at them all?
7. What if that range already holds the number?
8. If it doesn't, the number may touch the range below, the range above, both or neither. What should happen in each case? Show `only-two-ranges`, and before each step ask which case comes next.

## Traps

- **Joining one side only.** Ask: "1 and 3 have arrived. What does a 2 touch?" Let them run `join-both-sides-trap`.
- **Growing a range upward only.** Ask what happens when each number is one less than the last. Let them run `decreasing-arrivals`.
- **Letting a repeat in as a new number.** Ask what the range below already holds. Let them run `duplicates-only`.
- **Searching for a range that starts before the number, not at or before it.** Ask which range the search finds when the number is itself a start. Let them run `duplicates-only`.
- **Growing the range below but leaving the range above in the list.** Ask how many ranges are left once a gap is full. Let them run `two-ranges-then-bridge`.

## Prerequisites

- Sorted lists, and binary search for the last item at or before a value.
- Ranges with both ends included, and how to tell whether a number touches one.
