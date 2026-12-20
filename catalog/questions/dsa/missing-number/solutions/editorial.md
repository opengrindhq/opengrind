## Sort, then scan for the first gap

One number from 0 to n is missing, and the list comes in no order, so the gap could be anywhere.

Sort the list first. Then, as long as nothing below it is missing, each position holds its own number: position 0 holds 0, position 1 holds 1, and so on. So walk the sorted list and stop at the first position that holds something else.

The picture below walks the first example, `nums = [3, 5, 0, 1, 6, 2]`. Watch the green run grow until a box holds more than its position.

<figure data-figure="sort-scan"></figure>

Why is that position the answer? Call it i. The positions before it hold every number below i. The values are all different and in order, so the value at i is above i, and every later value is bigger still. So i is nowhere in the list.

If every position holds its own number, the list is 0 to n - 1, and n is the one missing: return it after the loop. Looking only for a jump between neighbours misses the other end. It never looks below the smallest value, so it answers 3 for `[3, 1, 2]`, whose missing number is 0. The test `missing-zero` catches it.

Sorting takes O(n log n) time and the walk O(n). Sorting in place needs no copy, only the sort's own working memory.

## Look each number up in a set

Sorting does more than the question needs. For each number from 0 to n, we only need to know: is it in the list?

A set answers that in one lookup, on average. Put every value in a set, then ask it about 0, 1, 2 and so on. The first number it lacks is the answer. The picture below runs this on the same example.

<figure data-figure="set-lookup"></figure>

The numbers asked about must run up to n itself. A loop that stops at n - 1 finds every number of `[2, 0, 3, 1]` and returns nothing, but the answer is 4. The test `missing-largest` catches it.

Building the set takes O(n) time, and so do the n + 1 lookups at most. The set holds every value, so it takes O(n) space.

## Exclusive-or every index and value together

Can the gap be found with no extra memory? Count what the list gives you. Its positions are 0 to n - 1, and its length is n. So every number from 0 to n shows up once among the positions and the length. Every number but the missing one shows up once more, as a value.

So the missing number is the only one met an odd number of times. Exclusive-or, written `^`, picks it out. It compares two numbers bit by bit and keeps a 1 wherever their bits differ. So `x ^ x` is 0, `x ^ 0` is `x`, and the order of the numbers doesn't matter. Fold every position, every value and n into one number, and each pair cancels.

Start `result` at n. At each position `i`, holding `v`, set `result` to `result ^ i ^ v`. The picture below runs this on the same example. Watch the table: each row is tinted once as an index and once as a value, except one.

<figure data-figure="xor-pairs"></figure>

Start from n, not 0. Starting from 0 leaves n out of the count. On `[0]` it returns 0, but the answer is 1. The test `example-3` catches it.

Sums give the same cancelling: add 0 to n, take away every value, and the missing number is left. With n at most 10,000 the sums stay small. Exclusive-or never needs more bits than the largest number has, so it can't overflow for any n.

One pass over the list takes O(n) time. Only `result` is kept, so the space is O(1).
