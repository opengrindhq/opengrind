## Try every number up to num

We can't call a square root function, so we can't ask for the root of `num`. But we can test any number: multiply it by itself and compare.

The root can't be larger than `num`. So the simplest way is to try every number from 1 to `num`. The picture below does this for the fourth example, `num = 10`. Watch how many squares are already past 10.

<figure data-figure="every-number"></figure>

It is correct, because no possible root is skipped. But a `num` near two billion can take two billion tries. That is O(n) time and O(1) space, which is too slow.

## Count up the roots

Most of those tries were wasted. A larger number always has a larger square. So once one square is more than `num`, every later square is too.

The picture below runs the same example and stops at the first square past 10.

<figure data-figure="count-up"></figure>

The cost is one try for each number up to the root, and at most one more. That is O(√n) time and O(1) space. The largest root is 46,340, so this is fast enough to pass. Still, each number that is too small rules out only itself.

## Narrow the range of roots

Look at the last step above. The blue numbers, too small, are all on the left. The orange ones, too big, are all on the right. So one try can settle a whole side:

- If a square is too small, that number and all smaller ones are out.
- If a square is too big, that number and all larger ones are out.

That is why we try the middle number, not the next one. Keep `low` and `high`, the first and last numbers still to try. Square the middle one, `mid`. On a match, return `true`. Otherwise move `low` to `mid + 1` or `high` to `mid - 1`.

The picture below runs this on 10. Watch each try cross out a whole side of what is left.

<figure data-figure="halve"></figure>

When `low` passes `high`, every number has been ruled out, so the answer is `false`. A search over possible answers like this is called binary search on the answer.

On 10, both ways take 4 tries. The gap shows on larger numbers. The picture below runs the first example, `num = 49`. Counting up would take 7 tries, and this takes 5.

<figure data-figure="found"></figure>

### Why nothing is missed

A number is ruled out only when its square is too small or too big, or when it lies beyond one like that. The root's square is exactly `num`, so the root is never ruled out. The loop always ends, because each try takes at least `mid` out of the range.

### Three traps

**Starting `high` too low.** Half of `num` looks like a safe top. But for `num = 1` it is 0, so the loop never runs and the answer is wrong. The test `one` catches this.

**Stopping one number early.** With `low < high`, the loop ends while one number is still untried. The test `one` catches this as well: 1 is the only number, and it is never tried.

**Overflow.** For the largest `num`, the first `mid` is about a billion. Its square doesn't fit in a 32-bit integer. Even `low + high` doesn't fit. So the C++ and Java code use 64-bit integers.

### Cost

Each try removes at least half of the numbers still to try. That is O(log n) time. For the largest `num`, it takes 31 tries where counting up takes 46,341. Only a few numbers are stored, so space is O(1).
