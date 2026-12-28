## Walk in from both ends

Any cut position could be the right one, and each cut gives two joins to test.

The simplest way is to build every join and compare it with its reverse. A string of `n` letters has `n + 1` cuts, so there are about `2n` joins of `n` letters each. That is O(n²) time. For 100,000 letters it is about 20 billion letters, which is too slow.

### Which cuts can work

Most of those joins never had a chance. Take one order first: the left piece from `a`, the right piece from `b`. Now pair letters from the outside: the first of `a` with the last of `b`, then the next pair in. A pair that matches rules nothing out. So look at the first pair that differs.

The picture below lists every join of `rainy` and `defer` in that order, one row for each cut. Watch which rows are crossed out, and why.

<figure data-figure="two-cuts-left"></figure>

At the first pair that differs, only two cuts are worth reading. One cuts just before the letter in `a`, so the middle comes whole from `b`. The other cuts just after the letter in `b`, so the middle comes whole from `a`.

So the algorithm for one order is:

1. Put `i` on the first letter of `a` and `j` on the last letter of `b`. While the two letters match, move both in.
2. If they meet or cross, every pair matched. Return `true`.
3. At the first pair that differs, read the letters from `i` to `j` in `a`, then the same positions in `b`. If either middle is a palindrome, return `true`.

Moving two positions toward each other like this is called two pointers. The picture below runs it on the same words.

<figure data-figure="one-order"></figure>

### Why no other cut helps

A cut between the pair puts both letters in the join. They face each other and differ, so the join fails.

A cut further out, on either side, keeps the same middle as one of the two cuts we read. It only swaps letters outside the middle, and those already match in the cut we read. So it can't work where that one fails.

This is also why both middles are read. For `rainy` and `defer`, the middle of `a` is `ain`, which fails. The middle of `b` is `efe`, which works.

### The other order

Those steps only cover joins that start with `a`. The left piece may also come from `b`, so run the same steps with the two strings swapped. The answer is `false` only when both orders fail.

The picture below shows a case where the swap is needed: `aaab` and `babb`. The first order fails at once. The second order matches all the way in.

<figure data-figure="both-orders"></figure>

Code that tries only one order returns `false` here, and the answer is `true`.

### Cost

For each order, the walk and the two middle checks read each position a fixed number of times. That is O(n) time. The code reads letters in place and never builds a join, so the space is O(1).
