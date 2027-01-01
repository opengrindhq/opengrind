## Pattern

Prefix counts indexed by value: store a running count once, then answer any range of values with one subtraction.

## Key insight

The multiples of `x` from `lo` to `hi` are the ones up to `hi`, minus the ones below `lo`. Both counts can be stored before any pair is looked at.

## Questions that lead there

1. Show `question`. Take the pair at positions 0 and 1. Which elements have a value from 2 to 4, and which of those does 2 divide?
2. Now take positions 0 and 3. Do the 4 and the 6 that sit between them count? Why not?
3. How would you count the valid pairs in the plainest way? Show `every-scan`, then step through it.
4. What gets read again for every pair? How much reading is that for 1,000 elements?
5. Suppose you knew how many multiples have a value up to 6. What else would you need, to know how many are from 4 to 6?
6. How could you get the count up to every value in one sweep? Show `running-counts`, then step through it.
7. Which two boxes does the pair 4 and 6 need? Show `two-reads`, then step through it.
8. Why does the smaller value need the box just before it, and not its own?
9. What does each pair cost now, and what did the stored counts cost?

## Traps

- **Counting between the positions.** Ask whether an element's place in the array matters, or only its value. Let them run `position-window-trap`.
- **Subtracting the smaller value's own box.** That drops the elements equal to it. Let them run `example-2`, where every interval is 5 to 5.
- **Skipping the order check.** A pair whose first value is larger is not counted, however many multiples it holds. Let them run `decreasing-run`, where k is 0 and the answer is 0.
- **Marking a value once however often it appears.** Each copy counts. Let them run `all-equal-small`.

## Prerequisites

- Nested loops over pairs of positions.
- The remainder test for divisibility.
- Running totals over a list.
