## Pattern

One pass over the list that keeps a count for each value, and the greatest and smallest so far.

## Key insight

You don't need to find a value's other copy. Remember how many times each value has come by, and a count above 1 says it repeats.

## Questions that lead there

1. Show `question`. How would you find the greatest and the smallest? How many times must you read each value?
2. What should the greatest and smallest start at, before you read anything? What if every value is negative?
3. How would you find the repeated values with no cleverness at all? Show `every-pair`, then step through it.
4. Most rows of that grid find nothing. How many pairs is that for 100,000 values?
5. When you meet the second 4, what would you need to remember to know it is a repeat, without looking back?
6. Show `count-pass`, then step through it. Why can the second copy of a value never change the greatest or the smallest?
7. The pass is over. Where are the repeated values now? Show `gather`, then step through it.
8. A value appears five times. Why is it still listed only once?
9. The gathered values come out as 4, then 1. What is left to do?

## Traps

- **Starting at 0.** Ask: "Is 0 in the list?" Let them run `all-negative` for the greatest, and `rising` for the smallest.
- **Only neighbours.** Ask: "Do two copies have to sit side by side?" Let them run `scattered-repeats`.
- **Listing every extra copy.** Ask: "How many times should a value with four copies appear in the answer?" Let them run `repeats-in-runs`.
- **Leaving the repeats in the order they were met.** Ask what order the answer wants. In Python or JavaScript, let them run `example-1`.
- **A plain `sort()` in JavaScript.** It compares numbers as text. Let them run `typical`.

## Prerequisites

- Lists and a single pass over them.
- Reading and changing a dictionary or map by key, and what a lookup costs.
