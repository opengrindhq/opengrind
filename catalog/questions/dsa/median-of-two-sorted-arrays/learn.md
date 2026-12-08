## Pattern

Binary search for a split point between the two lists, not for a value.

## Key insight

Cut each list at some point, so the left parts together hold half of all the numbers and every value on the left is at most every value on the right. The median then sits at the edge of that cut. The cut in one list fixes the cut in the other, so only the shorter list needs searching. That makes the time logarithmic in its length.

## Questions that lead there

1. Merging both lists first gives the answer. How many steps does that take, and which numbers of the merged list do you actually need?
2. If you take i numbers from the first list, how many must you take from the second so that the left part holds half of everything?
3. For a cut to be right, which two values must be compared?
4. When a comparison fails, which way should the search move the cut in the first list?
5. Why is it enough to search only the shorter list?

## Traps

- **Forgetting the average on an even count.** Ask: "With two middle numbers, what should the median be?" Let them run `even-pair-middle`.
- **Joining the lists without merging.** Ask whether the joined list is in order where the two lists meet. Let them run `interleaved-odd`.
- **One list empty.** Ask how a cut works when one of the lists has nothing in it. Let them run `one-empty-even`.

## Prerequisites

- Merging two sorted lists.
- Binary search on integers, including its loop bounds.
- The average of two numbers, and the median of an odd and an even count.
