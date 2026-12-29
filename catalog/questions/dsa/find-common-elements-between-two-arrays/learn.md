## Pattern

Membership lookup: put one list into a set, then walk the other list and ask the set about each position.

## Key insight

A position needs only a yes or no about its value. A set of the other list gives that in about one step. We walk the list, not its set, so every copy counts.

## Questions that lead there

1. Show `question`. Take the first position of nums1. What would you need to know to count it?
2. How would you find that out with no cleverness at all? Show `scan-each`, then step through the rows.
3. When the scan finds a match, why can it stop?
4. The two 6s in nums1 hold the same value. Does each one count?
5. Which positions made us compare a whole row or column? What did we learn from all that work?
6. Did we ever use where the match was? So what is the smallest question each position asks?
7. What could answer that question without a scan? Show `ask-the-set` at the start.
8. Why does nums1 sit beside the set of nums2, and not its own set?
9. The set holds 6 only once. Why is the count for nums1 still right? Step through the picture.
10. How much work is it now, for lists of length n and m?

## Traps

- **Counting shared values instead of positions.** Ask how many positions hold a 3. Let them run `repeats-count-each`.
- **One count for both answers.** Ask whether the two lists must have the same number of counted positions. Let them run `repeats-one-side`.
- **Asking a list's own set.** Every position then says yes. Let them run `example-3`, where nothing is shared.
- **Counting every match in a scan.** One position gets added several times. Let them run `repeats-count-each`.

## Prerequisites

- Walking a list with a loop and a counter.
- What a set is: a group of values with no repeats that can say whether it holds a value.
