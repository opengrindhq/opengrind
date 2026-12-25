## Check every number

The definition sounds like it needs a formula, but the limit says otherwise. `high` is at most 10,000, so there are at most 10,000 numbers to look at. Each has at most five digits.

So the brute force is to check every number on its own, and that costs at most 50,000 small digit steps. A computer does that in a few milliseconds. Here the brute force is also the answer: a cleverer count would save nothing you could notice.

What is left is to check one number correctly. Write it as text, so its digits are easy to reach. If it has an odd number of digits, skip it, because it has no two equal halves. Otherwise cut the text in the middle and add up the digits on each side. If the two sums are equal, add 1 to the count.

The picture below checks each number from 1230 to 1240. Watch the two sums.

<figure data-figure="halves"></figure>

Only 1230 counts. From 1231 to 1239 the last digit keeps growing, so the second half's sum moves further from 3. At 1240 the second half gives 4, which is still not 3.

### Why it's correct

The loop visits every number from `low` to `high` exactly once, so none is missed and none is counted twice. Each check is the definition itself: an even number of digits, then two equal sums.

Two wrong ideas come from reading the definition too fast. The first takes "symmetric" to mean that the number reads the same backward.

<figure data-figure="mirror"></figure>

A number with an even number of digits that reads the same backward always has equal sums. The reverse isn't true, as 1230 shows. With two digits both ideas agree, so the first two examples don't catch this. The third does, because 1010 counts.

The second wrong idea keeps numbers with an odd number of digits and leaves out the middle one. The picture below runs it from 95 to 115.

<figure data-figure="odd-length"></figure>

101 and 111 are counted by mistake. The definition asks for an even number of digits first, so test that before any sum.

Both ends of the range count too. When `low` and `high` are both 55, the answer is 1. A loop that stops before `high` returns 0.

### Cost

Let `n` be how many numbers are in the range, and `d` the most digits a number has. Each number takes one step per digit, so the time is O(n × d). Here `d` is at most 5.

The text of one number is all we keep, besides the count and the two sums. That is O(d) extra space.
