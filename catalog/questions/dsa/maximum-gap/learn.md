## Pattern

Bucket sort without the sorting: cut the range into equal buckets, and keep only the two end values of each.

## Key insight

The largest gap is at least the average gap. Make each bucket that wide, and no gap inside a bucket can win. Only gaps from one bucket to a later one are left to measure.

## Questions that lead there

1. Show `question`. The list is in any order. Which two values are neighbours on the line?
2. How would you find the largest gap with no time limit? Show `ordered-scan`, then step through it.
3. What does sorting cost, and what does it work out that we never use?
4. Eight values run from 2 to 23. How many gaps are there, and what do they add up to? Show `even-steps` with the equal gaps.
5. Could every gap be smaller than 3? Now show the real gaps.
6. If we cut the line every 3, how far apart can two values in one piece be? Show the buckets.
7. So which values of a bucket can be an end of the largest gap?
8. How do you find a value's bucket without searching? Show `fill`, then step through it.
9. With the buckets full, which gaps are left to measure? Show `walk`, then step through it.
10. What if every value is the same?

## Traps

- **Comparing only buckets side by side.** Ask: "What happens to a gap that crosses an empty bucket?" Let them run `empty-bucket-gap`.
- **Rounding the width down.** Ask: "How wide is a bucket when the range is smaller than the number of gaps?" Let them run `dense-range`.
- **Forgetting equal values.** Ask: "What is the width when the smallest and largest values are the same?" Let them run `two-equal`.
- **Returning the average gap.** Ask: "Is the largest gap ever above the average?" Let them run `uneven-spread`.

## Prerequisites

- Sorting, and why it puts neighbours side by side.
- Integer division, and rounding up.
- Keeping a smallest and a largest value as you go.
