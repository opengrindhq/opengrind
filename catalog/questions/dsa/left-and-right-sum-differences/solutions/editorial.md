## Keep a running left sum

Each answer depends on the whole list: everything before the position and everything after it. Doing that work again for every position is the trap.

The direct way does exactly that. At each position, add up the numbers before it, add up the numbers after it, and write how far apart the two sums are. It is correct but slow. Each of the `n` positions adds up the other `n - 1` numbers, so the time is O(n²). For 1,000 numbers that is about a million additions.

Most of that work is repeated. Move one position along, and almost every number stays on the side it was on.

### Two sums from one number

The left sum is easy to carry along. Moving one position to the right adds just one number to it, the one you step past.

The right sum needs no adding up at all. Every position splits the list into three parts: the numbers before it, the number at it, and the numbers after it. Together they always make up the total of the whole list. So subtract the two parts you know, and the third is left:

`right_sum = total - left_sum - nums[i]`

One pass finds `total`. A second pass starts with `left_sum` at 0. At each position it does three things, in this order:

1. Work out `right_sum` by subtracting.
2. Write the absolute difference between the two sums.
3. Add `nums[i]` to `left_sum`, ready for the next position.

The picture below runs this on the first example, `nums = [2, 5, 1, 6]`. Watch the grid: each row reads one number, and the grey cells are the additions we skip.

<figure data-figure="one-pass"></figure>

The sum of everything before a position is called a prefix sum. One variable is enough to hold it here, because each position needs only its own.

### Why it is right

When the walk reaches position `i`, `left_sum` holds exactly the numbers before `i`. It starts at 0, and each number joins only after its own position is answered. The total never changes, so the subtraction gives the exact right sum.

The ends need no special case. At position 0 the left sum is 0, and at the last position the right sum comes out as 0. A list with one number, such as `[7]`, has nothing on either side, so its answer is `[0]`.

### Three slips

**Leaving the minus sign on.** `left_sum - right_sum` is negative wherever the right sum is bigger. The picture below makes that slip on the same list. The test `two-elements` catches it too.

<figure data-figure="sign-left-on"></figure>

**Adding too early.** If `nums[i]` joins `left_sum` before the subtraction, it is counted on the left and taken away twice. On `[1, 100, 1]`, the test `large-center-element`, position 0 gives 99 instead of 101.

**Forgetting the number at the position.** `total - left_sum` still has `nums[i]` in it. On `[4, 9]`, the test `two-elements`, position 0 gives 13 instead of 9.

### Cost

One pass finds the total and one pass writes the answers, so the time is O(n). For 1,000 numbers that is about 2,000 steps instead of a million. Beyond the answer itself we keep only a few numbers, so the extra space is O(1).
