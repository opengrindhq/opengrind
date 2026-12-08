## Pattern

A search over indices where one comparison with a neighbour throws away half of the range.

## Key insight

Look at the slope at the middle. If the array climbs there, a peak must lie to the right, because the array has to come back down at the far end. If it falls there, the middle or something on its left is a peak. Either way, half the range can go.

## Questions that lead there

1. If the array is climbing at index 3, what do you know about index 4?
2. Can the array keep climbing all the way to the end? What happens at the last index?
3. If it falls at index 3, could index 3 itself be the peak?
4. So after one comparison at the middle, which half can you drop?
5. How many comparisons does it take to shrink a range of a thousand indices to one?
6. What must be true of the range at the moment the loop stops?

## Traps

- **Dropping the middle on a fall.** Ask: "Could the middle be the peak itself?" Let them run `sharp-middle`.
- **Stopping at the first climb.** Ask: "Does a climb mean its top?" Let them run `rising-run`.
- **Ignoring the ends.** Ask: "Can the first or the last index be a peak?" Let them run `falling-run`.

## Prerequisites

- Binary search over a sorted range, and how to halve it.
- Reading a neighbour comparison as a slope.
