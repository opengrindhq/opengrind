## Check every number

It is easy to tell whether a number's digits add up to 10. The hard part is how far away the `n`-th one is.

Call a number whose digits add up to 10 a **match**. The simplest way is to count up from 1, add the digits of each number, and stop at match number `n`. The picture below does this for `n = 5`. Watch how much turns grey for each green number.

<figure data-figure="every-number"></figure>

This is correct, because counting up meets the matches in order. But matches get rare as numbers get longer. For `n = 1,000,000` the answer is 20111220000010, so we would check 20 trillion numbers.

If the answer is `A`, that is O(A log A) time, since each number has about log `A` digits. It holds one number's digits at a time, which is O(log A) space.

## Count blocks of answers

We don't need to look at the numbers we pass. We only need to know how many there are.

All matches of the same length that share a first digit sit together. Call them a **block**. For three digits starting with 1, the other two digits must add up to 9. So the size of the block is the number of two-digit strings that add up to 9. Zeros in front are fine there, because those digits come after the 1.

That count depends only on how many digits are left and what they must add up to. So a small table holds every block size we will need.

### Fill the table and find the length

Let `ways[k][s]` be the number of strings of `k` digits that add up to `s`. Put a digit `d` in front, and the other `k - 1` digits must add up to `s - d`. So each box adds up boxes from the row above.

The same table gives the number of matches of each length. The first digit is 1 to 9, which leaves 9 down to 1 for the rest. Add up those nine boxes.

The picture below does both for `n = 47`. Green is a box being filled, and the blue boxes are added up to fill it. The purple boxes add up to the number of matches of one length. The lower grid shows why those boxes: what each front digit leaves for the rest.

<figure data-figure="count-lengths"></figure>

Skipping the nine two-digit matches leaves us looking for number 38 among the three-digit ones.

### Skip blocks, one digit at a time

Now try each first digit from 1 up, and look up the size of its block.

- **Our place is past the block.** Skip it, and take its size off the place.
- **Our place is inside the block.** Keep that digit. Then choose the next digit the same way.

Watch the crosses in the picture below. Four lookups pass 34 numbers. The row we keep turns blue, and the rows from 6 to 9 are never looked at.

<figure data-figure="skip-blocks"></figure>

Building a number like this, with a table of counts for the digits still to come, is called digit DP.

### Why it is correct

Blocks are in increasing order, because a smaller first digit makes a smaller number of the same length. We only skip a block when all of it comes before the answer. So the place always says where the answer stands among the numbers not yet skipped.

The first digit must start at 1. If it could be 0, shorter numbers would be counted a second time. For `n = 10` that gives 019 instead of 109.

A block that ends exactly on our place holds the answer, so keep it. For `n = 9`, the nine two-digit matches must not be skipped: the answer is 91, the last of them.

### Cost

Let `D` be the number of digits in the answer, at most 19 here. The table has `D` rows of 11 boxes, and each box adds up at most 10 others. Choosing the digits tries at most 10 values at each position. So the time is O(D) and the space is O(D).
