## Pattern

Bits across a range: work out what the numbers in between must do from the two ends alone.

## Key insight

While the two ends differ, the last binary digit changes somewhere between them, so it is 0 in the answer and can be dropped. Once the ends are equal, every number between them is equal too, so the digits left all survive.

## Questions that lead there

1. Show `question`. When does a column keep its 1 after the AND?
2. How would you get the answer straight from the rule? Show `scan`, then step through it.
3. Which number made `result` drop, and could a later number bring that 1 back?
4. How many numbers would that loop visit in the widest range?
5. Take any two numbers in a row. What do you know about their last digits?
6. So if `left` and `right` differ, what is the last digit of the answer?
7. Drop that digit from both ends. What can you ask about the ends you have now? Show `drop-columns`, then step through it.
8. In the second step both ends finish in 1. Why is that column still lost?
9. When the ends are equal, what do you know about every row between them?
10. The ends meet at 2. How do you turn that into the answer?

## Traps

- **Only the ends.** Ask what the numbers in the middle hold where the ends agree. Let them run `nine-to-fifteen`.
- **Forgetting the shift back.** Ask what the shared value means once some digits have been dropped. Let them run `eight-to-thirteen`.
- **Scanning the range.** Ask how many numbers the loop visits. Let them run `whole-range`.

## Prerequisites

- Binary numbers and the bitwise AND.
- Shifting bits left and right, and what each shift does to a number.
