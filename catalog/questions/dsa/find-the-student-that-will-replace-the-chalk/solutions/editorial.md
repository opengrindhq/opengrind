## Follow the class one trip at a time

The rule is easy to follow. The hard part is that the class may go round thousands of times before anyone runs short.

Start by doing what the statement says. On each turn, compare the pieces left with what the student needs. If there are too few, return that student. Otherwise take the pieces and move on. After the last student, start again from student 0.

The picture below runs this on the fourth example, where `chalk = [2, 1, 3]` and `k = 16`. One row of pieces is one trip round the class. Watch how alike the first two rows are.

<figure data-figure="every-turn"></figure>

This is correct, because it takes every turn in order. The cost depends on how many trips the chalk lasts. If one trip uses `S` pieces, there are about `k / S` full trips of `n` turns each. That is O(n · (1 + k / S)) time and O(1) space.

Five students who use one piece each, with almost a billion pieces, take almost a billion turns. That is too slow.

## Remove the full trips, then scan once

Every full trip uses the same number of pieces, and it ends back at student 0. So it changes nothing except how much chalk is left.

<figure data-figure="full-trips"></figure>

We don't need to walk those trips, or even count them. Add up `chalk` to get `trip`, the pieces one trip uses. Then `k % trip` is what is left after the last full trip. This is called taking `k` modulo the total: the remainder after dividing.

Now walk the class once with what is left. The picture below runs this on the same example. The full rows are gone before the first turn, so three turns do the work of nine.

<figure data-figure="one-scan"></figure>

### Why it is correct

Nobody runs short during a full trip, because there is enough chalk for everyone in it. So removing full trips never removes the answer. The next turn is still student 0's.

What is left is always less than one trip needs. So someone must run short on this last walk, and one pass is enough. The final `return -1` in the code is never reached.

### Where it goes wrong

A student who needs exactly what is left has enough. They use the last piece, and the next student is the one who runs short. The picture below shows this with `chalk = [2, 3, 4]` and `k = 5`.

<figure data-figure="exact-fit"></figure>

So the test is `left < use`. With `left <= use`, the code stops at student 1 here, and the answer is 2.

Taking away only one trip is another mistake. With `chalk = [1, 1, 1]` and `k = 10`, seven pieces are left after one trip. That is enough for the whole class again, so the walk ends with no answer.

In C++ and Java, keep `trip` in a 64-bit integer. With 100,000 students using up to 100,000 pieces each, it can reach 10 billion, which does not fit in 32 bits.

### Cost

One pass adds up the chalk and at most one more finds the student. That is O(n) time, whatever `k` is. We store only `trip` and `left`, so it is O(1) space.
