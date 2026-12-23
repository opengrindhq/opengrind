## Pattern

Binary search on where to cut, not on a value: how many numbers the shorter list gives to the left half.

## Key insight

The left half of all the numbers is the front of one list plus the front of the other. Choosing how many come from one list fixes how many come from the other. Two comparisons across the lists prove a choice right, or say which way to move.

## Questions that lead there

1. Show `question`. What would you do with no limit on time? Show `sort-all` one part at a time.
2. Which numbers of the sorted list did we use? Did the order of the others matter?
3. Show `halves` up to the two lists. If the left half needs 4 numbers, which part of each list can they come from?
4. We take 1 from `nums1`. How many must `nums2` give? Show the left half.
5. Which pairs must you compare to be sure no left number is bigger than a right one? Show the two checks, then the median.
6. Show `search`. The first try takes 2 from each list. Which pair is in the wrong order?
7. Would taking 3 from `nums1` fix that pair? What does that rule out? Step through the rest.
8. What do you compare when a list gives nothing to the left half?
9. How does the last step change for an odd count? Show `odd-count`, then step through it.
10. Why search the shorter list?

## Traps

- **Returning one middle number on an even count.** Ask: "With two middle numbers, what is the median?" Let them run `even-pair-middle`.
- **Joining the lists without sorting.** Ask whether the joined list is in order where the two lists meet. Let them run `interleaved-odd`.
- **An empty list.** Ask what the checks compare when one list has no numbers. Let them run `one-empty-even`.
- **A strict comparison across the cut.** Ask whether equal numbers may sit on both sides. Let them run `repeated-values`.
- **Searching the longer list.** Ask how many the short list must give when the long one gives all its numbers, or none. Let them run `first-longer-all-above`.

## Prerequisites

- Binary search, including how its two bounds move.
- The median of an odd and an even count.
