## Try every digit set

Many numbers can share a digit sum. Both 19 and 1234 add up to 10, and so do 28 and 91. We want the smallest, without checking every number.

No digit repeats, so there are only nine digits to decide about. Each is either used or not. That makes 2^9 − 1 = 511 non-empty sets.

For one set, the smallest number puts its digits in ascending order: 19, not 91. So build that number for every set. Keep it when its digits add up to `n`, and return the smallest one kept.

The code counts `mask` from 1 to 511. Written in binary, `mask` has nine places, one for each digit. A 1 means the digit is in the set.

This is correct, because no set is skipped. It costs 511 × 9 steps, about 4,600, however large `n` is. That is O(1) time and O(1) space.

Nine sets add up to 10. The picture below lists them. Watch what makes 19 the winner.

<figure data-figure="same-total"></figure>

## Take the largest digits first

The picture shows two rules. A number with fewer digits is smaller. Between numbers with equally many digits, the smaller front digit wins.

**Large digits at the end help with both.** They cover the most of `n`, so fewer digits are needed. They also leave the least for the front.

So go through the digits from 9 down to 1. Take a digit when it fits in what is left of `n`, and write it in front of the others. The digits come out in ascending order with no sorting. Taking the best-looking choice at each step, and never undoing it, is called a greedy method.

The picture below runs this for `n = 20`. The orange level is what was left when each digit was tried. Watch it fall, and see which columns still fit under it.

<figure data-figure="largest-first"></figure>

The 9 and the 8 cover 17 of the 20. The 3 that is left becomes the front digit.

### Why it's correct

While digits fit, the walk takes 9, 8, 7 and so on. Say the next one is too large after `k` digits. If something is left, it is smaller than every digit taken, so one unused digit equals it exactly.

- **Fewest digits.** No `k` digits add up to more than the `k` largest, and those fell short. So at least `k + 1` are needed, and we use `k + 1`.
- **Smallest front digit.** The front digit is `n` minus the others. The others are the largest there are, so the front digit is as small as it can be. Any other choice behind it would make the front digit larger.

If nothing is left after `k` digits, those `k` are the only set of that size that reaches `n`.

### When there is no answer

All nine digits add up to 45. The picture below tries `n = 50`.

<figure data-figure="digits-run-out"></figure>

So if anything is left after the 1, return -1. The other case is `n = 0`: no digit is taken, so there is no positive number, and the answer is -1 again.

### The trap

The digits are taken largest first, but they must not be written in that order. The picture below makes that slip with `n = 11`.

<figure data-figure="order-taken"></figure>

It returns 92 instead of 29. Each new digit belongs in front. The code does that with `place`, which grows from 1 to 10 to 100.

### Cost

The loop always runs nine times, so the time is O(1). Three integers are kept, so the space is O(1).
