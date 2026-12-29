## Pattern

Division blocks: many divisors in a row give the same rounded quotient, so handle each such group in one step.

## Key insight

While the number of copies needed to reach `b` stays the same, a larger new `a` makes both x and y larger. So only the first value of each group can be the best.

## Questions that lead there

1. Show `question`. Which numbers can you change, and what must be true afterwards?
2. Say the new a is fixed at 7 and b is 17. What is the least y? How many copies of 7 is that?
3. Does it ever help to raise a past b? What happens to x and to y there?
4. Show `every-raise`, then step through it as far as new a 11. From 9 to 11, what stays the same and what grows?
5. By how much does the total grow at each of those steps? Can it ever come down while the copies stay the same?
6. Step to the end. Which columns could we have left empty?
7. How would you find where a group ends without trying each value? Show `last-of-group`.
8. What do we do when one copy is enough?
9. Show `block-jump`, then step through it. How many columns did it fill?
10. For b = 10^9, about how many groups can there be?

## Traps

- **Never raising a.** Ask: "Can adding to a be cheaper than adding to b?" Let them run `raise-a-trap`: it returns 2, and the answer is 1.
- **Stopping when the total first climbs.** Ask what happens when one copy fewer is enough. Let them run `seventeen-and-five-thousand`.
- **Ending a group one value late.** Dividing b, not b − 1, by one copy fewer skips a value whose copies land exactly on b. Let them run `example-1`: it returns 3, and the answer is 2.
- **Dividing by zero.** When one copy is enough, one copy fewer is none. Let them run `a-above-b`.
- **Rounding the copies down.** The copies then stop short of b, and y comes out negative. Let them run `two-and-three`.

## Prerequisites

- Division that rounds down, and how to round up with it.
- What it means for one number to divide another.
