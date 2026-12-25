## Pattern

Count the copies of each value in a hash map, then add the counts of values that differ by one.

## Key insight

A harmonious subsequence holds exactly two values, x and x + 1, and it can keep every copy of both. So its best length is the two counts added together, and the order of the list does not matter.

## Questions that lead there

1. Show `question`. How many different values can a harmonious subsequence hold? Why not three?
2. If you fix the two values, which elements would you keep?
3. We only return a length. Does the order of the list still matter? What could you do to the list, then?
4. Show `window`, then step through it. Why do the first two windows not count?
5. When the 6 joins, the 4s leave. Could a later value ever need them?
6. What did the sorting really give us? Could you get that without it?
7. Show `tally`, then step through it. What do two rows that touch tell you?
8. Show `join`, then step through it. Which value should each one look for, and why only that one?
9. What does the 7 do when it finds no partner?

## Traps

- **Counting equal values.** Ask what the largest minus the smallest is in a list of sevens. Let them run `equal-only-trap`.
- **Trusting the most common value.** Ask whether it must be in the best pair. Let them run `popular-value-trap`.
- **Adding both neighbours at once.** Ask how far apart the largest and smallest are if a value joins the one below and the one above. Let them run `tied-neighbours`.

## Prerequisites

- Counting with a hash map.
- Sorting, and a window whose two ends move right over a list.
