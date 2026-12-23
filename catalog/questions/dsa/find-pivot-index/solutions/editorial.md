## Check every position

Whether a position balances depends on the whole list: everything before it and everything after it. No number on its own can tell you.

The direct way tests each position in turn. Add up the numbers before it, then the numbers after it. Return the first position where the two totals match.

The picture below runs this on the first example, `nums = [2, 3, -1, 8, 4]`. Its grid has a row for each position tested. Blue cells are added into `left`, and orange cells into `right`. The position's own number goes into neither.

<figure data-figure="both-sides"></figure>

It is correct: it tests positions from the left, so the first match is the leftmost. But it is slow. Each of the `n` positions adds up to `n - 1` numbers. For 10,000 numbers that is about 100 million additions, so this is O(n²) time. It stores only two sums, which is O(1) extra space.

Compare one row of the grid with the next. Almost every number is the same, and it is added up again.

## Keep a running left total

The left side is easy to keep up to date. Moving one position along adds just one number to it, the one you step past.

The right side needs no adding up either. The whole list is always three parts: `left`, the number here, and `right`. So if you know the total of the whole list, two subtractions give the right side:

`right = total - left - nums[i]`

So one pass finds `total`. A second pass walks from the left with `left` starting at 0. At each position, work out `right` and compare. If they differ, add `nums[i]` to `left` and move on.

The picture below runs this on the same example. Watch the grid: each row now reads one number, and the grey cells are the additions we skip.

<figure data-figure="running-left"></figure>

This is a prefix sum: the total of everything before a position. Here one variable holds it, because each position needs only its own.

### Why it is right

When the walk reaches position `i`, `left` holds exactly the numbers before `i`. It starts at 0, the total of no numbers, and takes in each number only after that position is tested. The subtraction then gives the exact right total, whatever the signs. Every position is tested in order, so the first match is the leftmost.

Negative numbers mean the totals can go up and down. So you can't stop early because `left` has grown past `right`. In the example, `right` goes from 11 up to 12 before the match.

If no position matches, the answer is -1. The picture below shows the second example, where all four positions fail.

<figure data-figure="no-balance"></figure>

### The order inside each step

Compare first, then add the number to `left`. Adding it first counts the number on its own left side. The picture below makes that slip on `nums = [6, -2, 4, 1, 1]`, the test `pivot-with-value`. The answer is position 1, with 6 on each side.

<figure data-figure="own-on-left"></figure>

The ends are real answers too. On `[9, 4, -4]`, the test `pivot-at-start`, position 0 works: nothing is before it, and 4 and -4 add up to 0. A loop that starts at position 1 misses it.

### Cost

One pass finds the total and one tests the positions, so this is O(n) time. It keeps three numbers, `total`, `left` and `right`, which is O(1) extra space.
