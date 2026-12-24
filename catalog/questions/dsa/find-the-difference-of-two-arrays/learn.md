## Pattern

Membership lookup in both directions: put each list in a set, then ask each set about the other's values.

## Key insight

Showing that a list lacks a value takes a scan of the whole list. A set answers the same question in about one step, and it keeps one copy of each value. So build one set per list, and give each different value one lookup in the other set.

## Questions that lead there

1. Show `question`. Which values belong in the first answer, and which in the second?
2. The 3 is in both lists. Which answer does it go in?
3. How would you check that `nums2` doesn't hold the 1, with no cleverness at all?
4. Show `scan-each`, then step through the rows. Why does the second 1 add nothing?
5. Do the rows alone give the second answer? Step through the columns.
6. With 1,000 numbers in each list, how many comparisons could one direction take?
7. What could you build once from a list that says at once whether it holds a value?
8. Show `lookup`. Why are there fewer rows and columns than before?
9. Step through it. When the set of `nums2` says no to 1, which cells does that settle?
10. Why don't we need to check for a repeat in the answers any more?

## Traps

- **Keeping repeats.** Ask: "If a value appears three times in one list, how many times is it in the answer?" Let them run `repeats`.
- **Comparing counts.** Ask: "A value is in both lists, but more often in one. Does it belong in an answer?" Let them run `uneven-counts`.
- **Forgetting the second direction.** Ask: "Which list are the second answer's values missing from?" Let them run `subset`, where the first answer is empty but the second is not.

## Prerequisites

- Lists, and a single pass over one.
- What a set is: it keeps one copy of each value, and checking whether it holds one is quick.
