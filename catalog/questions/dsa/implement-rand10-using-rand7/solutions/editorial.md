## Pair two calls, keep 1 to 40, draw again otherwise

`rand7` has seven outcomes, and we need ten equal shares. Seven outcomes can't even cover ten answers, so one call is not enough.

### Two calls make 49 equal outcomes

Call `rand7` twice, and name the results `a` and `b`. There are 7 × 7 = 49 pairs, and each one is equally likely. Give every pair its own number:

`x = (a - 1) * 7 + b`

The first draw picks one of seven rows, and the second picks a place in that row. So `x` is any number from 1 to 49, with equal chance.

Adding the two draws would not work. A sum of 2 comes from one pair, but a sum of 8 comes from seven.

### Share them out in rows of ten

We could turn `x` into an answer with a remainder: `(x - 1) % 10 + 1`. That is the column `x` falls in when the numbers are written in rows of ten. But 49 is not a multiple of 10. The picture below shows who loses out, and what to do about it.

<figure data-figure="shares"></figure>

So keep `x` only when it is at most 40, the largest multiple of ten that fits in 49. For 41 to 49, forget the pair and draw both numbers again. Trying again until the outcome is one we can use is called rejection sampling.

The picture below runs this on the first example, one pair of draws per step. Watch the two pairs in the middle: they land on the crossed-out row, so the second call has to try three times.

<figure data-figure="draw"></figure>

### Why it is fair

Each of the 40 kept numbers is equally likely, and each answer owns exactly four of them. A refused pair changes nothing. The new draws don't depend on the old ones, so the next attempt has the same equal chances.

The cut-off must be exact. With `x < 40`, the number 40 is refused too. Answer 10 then owns three numbers while the others own four, so it comes up nearly a quarter less often than it should. Short runs look fine, but `hundred-thousand-b` catches it.

### Cost

An attempt succeeds with chance 40/49. So it takes 49/40 attempts on average, which is about 2.45 calls to `rand7`. That is O(1) expected time per answer. No limit holds for one unlucky call, but long streaks are very rare: five refusals in a row happen about once in 5,000 answers. Only a few numbers are stored, so the space is O(1).
