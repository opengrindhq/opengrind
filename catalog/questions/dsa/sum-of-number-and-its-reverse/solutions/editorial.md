## Try every starting number

One choice of `x` fixes both parts of the sum, so there is only one number to find. The hard part is that the reverse jumps around. The reverse of 9 is 9, but the reverse of 10 is only 1. So we can't work out `x` from `num` by a simple sum.

We can check any `x` quickly: reverse its digits, add, and compare with `num`. The simplest plan is brute force. Try 0, then 1, then 2, and so on. The question is where to stop.

### Where to stop

A reverse is never negative, so `x` plus its reverse is at least `x`. Once `x` is above `num`, the total is above `num` too. So only the numbers from 0 to `num` can work.

The picture below runs the search on 5. Compare the blue columns with the green line: 6 and 7 are above it before any reverse is added.

<figure data-figure="up-to-num"></figure>

No total is 5, and every `x` that could work was tried. That is what makes `false` a safe answer.

### Don't stop early

The totals don't climb steadily. In the next picture `num` is 11, and the total passes 11 as early as `x = 6`. Watch what happens at `x = 10`.

<figure data-figure="falls-back"></figure>

The digits of 10 reversed are 01, and a zero at the front counts for nothing. So the total drops from 18 to 11. Code that stops at the first total above `num` misses this, and fails the test `ten-and-one`.

### Why half of num is not enough

It is tempting to try only up to half of `num`, as if the two parts were equal. The picture shows that search on 11.

<figure data-figure="half-search"></figure>

When `x` ends in zeros, its reverse has fewer digits, so `x` can be nearly all of the total. The same happens with 161, where only `130 + 31` works.

### Why it is correct

The code returns `true` only after finding an `x` whose total is exactly `num`. It returns `false` only after trying every `x` from 0 to `num`, and no larger `x` can work. Zero needs no special case: `0 + 0 = 0`, so the search must start at 0.

### Cost

There are at most `num + 1` numbers to try. Reversing one takes a step per digit, so the time is O(num × digits). With `num` at 100,000, that is about 100,000 numbers of at most six digits, or roughly half a million small steps. That is fast enough, so no cleverer method is needed.

Only a few numbers are kept at a time, so the extra space is O(1).
