## Pattern

Membership lookup: put one list in a set, then ask the set about each value of the other list.

## Key insight

Finding out whether a list holds a value can take a scan of the whole list. A set answers the same question in about one step. Build it once from `nums1`, and one pass over `nums2` finds every shared value.

## Questions that lead there

1. Show `question`. Which values belong in the answer, and how many times is each listed?
2. How would you check whether `nums2` holds the 4, with no cleverness at all?
3. Show `scan-each`, then step through it. Why is the second 4 skipped?
4. In the last row, how many comparisons did it take to learn that 6 isn't there?
5. With 1,000 numbers in each list, how many comparisons could that be?
6. What could you build once from `nums1` that says at once whether it holds a value?
7. Show `lookup`, then step through it. When the set says no to 5, which cells does that settle?
8. The set says yes to 9, but not which row matched. Why is that enough?
9. The second 9 is in the set too. What keeps it from being listed twice?

## Traps

- **Repeats in the answer.** Ask: "If a shared value appears twice in the first list, how many times is it in the answer?" Let them run `repeat-trap`.
- **A table one slot short.** An array with a slot for each possible value also works here. Ask: "How many different values are there from 0 to 1000?" Let them run `value-limits`.
- **Stopping at the first shared value.** Ask: "Could there be more than one?" Let them run `several-common`.

## Prerequisites

- Lists, and a single pass over one.
- What a set is: it keeps one copy of each value, and checking whether it holds one is quick.
