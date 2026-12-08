## Pattern

Count once, then sweep a split point and update the counts as it moves.

## Key insight

Both halves must have the same dominant value, and that value must then dominate the whole list. Since only one value does that, you only have to track one value, and each cut needs one count that changes by one at a time.

## Questions that lead there

1. What does a valid cut require about the two halves?
2. If one value is more than half of each half, how many times does it appear in the whole list?
3. How many values can dominate the whole list?
4. As the cut moves one place to the right, which count changes?
5. How do you get the count on the right side without counting it again?
6. Does a side with exactly half of its places count as dominant?

## Traps

- **Checking only the left side.** Ask: "The left side is fine. What about the right side?" Let them run `left-side-only`.
- **Accepting exactly half.** Ask: "Is a value that fills exactly half of a list dominant?" Let them run `exact-half`.

## Prerequisites

- Counting values with a map or a counting table.
- Prefix sums, or keeping a running count as you scan from left to right.
