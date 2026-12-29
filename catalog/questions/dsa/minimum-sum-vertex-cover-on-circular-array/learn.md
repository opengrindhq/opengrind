## Pattern

Dynamic programming along a line, with a ring opened into a line: settle the first number, then pick or leave out each of the others, building on the two totals before it.

## Key insight

The walk along a line only remembers the number just before. In a ring, the last number also needs to know what happened to the first. So settle the first number up front. If it is picked, its two pairs are covered and the rest is a line with free ends. If it is left out, the rest is the same line with both ends forced. Walk the line once for each case and keep the smaller total.

## Questions that lead there

1. Show `question`. If a number is left out, what must happen to its two neighbours?
2. If you checked every set of numbers, how many sets are there for 200,000 numbers?
3. Forget for a moment that the ends touch. Walking along the line, what do you need to know about the number before?
4. If you pick this number, which of the two totals before it can you build on? And if you leave it out?
5. Show `line-trap`, then step through it. Before the last step, ask which numbers the smallest total leaves out. Is that allowed in the ring?
6. What would you have to know about the first number when you reach the last?
7. Show `split` at its first stage. The first number is picked. Which pairs are left to cover, and what shape do they make?
8. Now show the second stage. The first number is left out. What does that force?
9. How can you force the first end of the line to be picked, without changing the loop? And the last end?
10. Show `two-lines`, then step through it. At each step, ask what the two new totals will be. At the end, ask why one of the last two totals can't be used.
11. What happens when there are only two numbers?

## Traps

- **Treating the ring as a line.** Ask whether the first and last numbers can both be left out. Let them run `wrap-trap`: the line gives 0, and the answer is 5.
- **Forcing only one end.** With the first number left out, ask which two pairs still need covering. Let them run `odd-ring` without forcing the last number: it gives 6, and the answer is 9.
- **Always leaving the first number out.** Ask whether a small first number could be worth picking. Let them run `rising`: leaving out the 1 costs 20, and the answer is 16.
- **Picking the smaller number of every pair.** Ask whether one number can cover two pairs at once. Let them work out `rising` by hand: that rule gives 28, and the answer is 16.
- **Updating pick before leave reads it.** Ask which old total the new leave should copy. Let them run `example-1`: with the new pick copied, it gives 12, and the answer is 6.

## Prerequisites

- Walking a list once with a running total.
- Splitting a problem into cases that together hold every answer.
