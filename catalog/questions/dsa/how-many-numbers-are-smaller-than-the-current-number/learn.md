## Pattern

Count things by value, then turn the counts into running totals.

## Key insight

Equal numbers are not smaller than each other. Once you know how many numbers sit below each value, every number's answer is one lookup.

## Questions that lead there

1. Pick one number. What exactly do you need to compare it with?
2. How many comparisons does checking every pair take for 500 numbers?
3. The values are only 0 to 100. What repeats in your comparisons?
4. If you knew how many numbers hold each value, how would you get the count below a given value?
5. Does a number with an equal value add to that count? Why not?

## Traps

- **Counting distinct values.** Ask what happens when two smaller numbers share a value. Let them run `repeated-smaller`.
- **Losing repeats in a table.** Ask which position a value gets when it appears several times. Let them run `all-sevens`.
- **Counting equal numbers.** Ask whether a number is smaller than itself. Let them run `all-sevens`.

## Prerequisites

- Lists and loops.
- Counting with an array or a map.
