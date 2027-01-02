## Test every arrangement

Checking one arrangement is easy: add up two sums. The trouble is how many arrangements there are.

The simplest way is to write each one out and test it. Start with the digits in increasing order and keep stepping to the next larger arrangement. That order never writes the same string twice, even when digits repeat.

The picture below does this for `3300`. Watch the two sums at the end of each row.

<figure data-figure="every-arrangement"></figure>

Four of the six match, so the answer is 4. Each test reads `n` digits, so the time is O(n) for each distinct arrangement. The space is O(n). Six arrangements are fine, but 80 digits can have more than 10⁷⁰.

## Share out the copies, then count the orders

Being balanced doesn't depend on the order within a side. It depends only on which digits each side gets.

So decide how many copies of each digit go to the even indices. The odd indices get the rest. A way to share fits when two things hold: the even side is full, and it adds up to half the total. If the total is odd, no half exists and the answer is 0.

Then count the orders. A side with `m` places has `m!` orders if its digits all differ. Swapping equal digits changes nothing, so divide by the factorial of each digit's number of copies. Any order of one side goes with any order of the other, so multiply the two counts.

The picture below shares out the digits of `3153`.

<figure data-figure="share"></figure>

Every balanced string comes from exactly one way to share, so nothing is missed or counted twice. Skip the division and the count is too high: `1001` gives 16 instead of 4.

The factorials are huge, so they are kept modulo `10^9 + 7`. A remainder can't be divided directly. Multiply by the inverse instead: the number that gives 1 when multiplied by the factorial, modulo `10^9 + 7`.

With up to ten digit values, each way to share takes about ten steps. But eight copies of each digit can be shared in hundreds of millions of ways. The space is O(n).

## Count the even-index digits, then the orders

Many ways to share look the same from here on. Say two of them have put the same number of digits on the even side, with the same sum. Whatever the later digits do, both will fit or both will fail.

So keep one box for each pair: how many digits the even side has, and their sum. The box counts all the ways that lead there. Take the digit values one at a time, and for each box try every number of copies to put in. This is dynamic programming: each digit's boxes are worked out from the boxes before it.

The picture below runs it on `1023`. Every digit appears once, so each is either left out or put in. Watch the corner box: two digits with sum 3.

<figure data-figure="boxes"></figure>

Two different ways, 1 with 2 and 0 with 3, meet in the corner box. From there they are one number.

### When digits repeat

We can't divide at the end any more, because a box no longer knows which copies it holds. So divide on the way. Putting in `e` of a digit's `c` copies multiplies the count by the inverses of `e!` and `(c - e)!`. The first covers the even side and the second the odd side.

At the end, multiply the corner box by the factorials of the two sides' lengths. That gives the same products as before, added up in a different order.

### Cost

Let `S` be half the total, at most 360. There are O(n × S) boxes. Each box tries every number of copies of every digit, which is O(n) tries over all the digits together. So the time is O(n² × S), and keeping the boxes takes O(n × S) space.
