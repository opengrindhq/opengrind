## Check every number

Every number from 1 to `n` goes into the answer once. The only question is its sign. A number in `num1` is added, and a number in `num2` is subtracted.

So walk through the range and test each number. If `m` divides it, subtract it from `result`. If not, add it. There is no need to keep the two sums apart.

The picture below walks `n = 8` with `m = 3`. Watch the result drop at 3 and at 6.

<figure data-figure="number-by-number"></figure>

It is correct because each number is added or subtracted exactly once, by the rule in the question. The loop must include `n` itself. The test `two-by-two` catches a loop that stops one short.

It looks at each number once, so it takes O(n) time. It keeps one running result, so O(1) space. With `n` at most 1,000, that is already fast enough.

## Add the multiples in one step

The loop tests every number, but the numbers that `m` divides are easy to list. They are `m`, `2m`, `3m` and so on: the multiples of `m`. Can we get the answer from them alone?

Start from the total of all the numbers. It counts every multiple as a plus, but the answer needs a minus. The picture below fixes that in two moves, with `n = 9` and `m = 2`.

<figure data-figure="take-away-twice"></figure>

So the answer is `total − 2 × num2`. Only two sums are left to find, and neither needs a loop.

Take `num2` first. The multiples are `m` times 1, 2, 3 and so on. The last is `m` times `k`, where `k` is `n ÷ m` rounded down. Draw each multiple as a row of boxes.

<figure data-figure="half-the-boxes"></figure>

So `num2 = m × k × (k + 1) ÷ 2`. The total has the same shape, with boxes of 1 and `n` rows. It is `n × (n + 1) ÷ 2`. A sum of numbers that rise by the same step, like both of these, is called an arithmetic series.

The picture below works through the code on the same example, one line at a time.

<figure data-figure="by-formula"></figure>

### Why it is correct

Every multiple up to `n` is `m` times one of 1 to `k`, so none is missed. Numbers that `m` does not divide are only in the total, so they stay a plus.

The ends of the range need no special case:

- If `m` is bigger than `n`, then `k` is 0 and `num2` is 0. The answer is the total. The test `larger-m` checks this.
- If `m` is 1, every number is a multiple. The answer is minus the total, as in `every-number-divisible`.

### Two near misses

**Taking away only the largest multiple.** It is easy to work out `m × k` and stop there. The test `last-multiple-trap` catches it: this returns 9, not −3.

<figure data-figure="largest-only"></figure>

**Taking `num2` away once.** That leaves `num1`, not `num1 − num2`. The first example catches it: 36 − 9 is 27, but the answer is 18.

### Cost

There are four short sums, however large `n` is. That is O(1) time and O(1) space. At 1,000 numbers you would not notice the difference from the loop. It would matter if `n` were huge.
