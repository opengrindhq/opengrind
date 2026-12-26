## Check every base

A palindrome in one base may be nothing like one in the next. The digits are all worked out again, so no base tells us about another.

The simplest way is to check them all. To write `n` in a base, keep dividing by the base. Each remainder is a digit, and the last digit comes out first. Then compare the digits with the same digits turned around. If a base fails, stop: the answer is `false`.

The picture below does this for 15. Watch what happens after base 2 passes.

<figure data-figure="peel-digits"></figure>

It is tempting to check base 2 only, but `base-two-trap` is this very 15. Checking bases 2 and 3 is better, and still wrong. The next picture shows the number in `two-three-trap`.

<figure data-figure="past-three"></figure>

The search is correct because it returns `true` only after every base has passed. The range must include base `n - 2`. Leave it out and 5 is checked in base 2 only, where it is the palindrome `101`. `example-1` catches that.

Writing `n` in one base takes O(log n) divisions, and there are fewer than `n` bases. So the time is at most O(n log n), and the digits take O(log n) space. In practice it stops far sooner. No `n` up to 100,000 gets past base 4.

That is odd. Every search ends early, and every answer is `false`. Is there a reason?

## Look only at the largest base

One failing base is enough. So we want one base where `n` always fails, with digits we can work out before we know `n`.

**Take the largest base, `n - 2`. For `n` from 5 up, it goes into `n` once, with 2 left over.** Those are the two digits, 1 and 2, and they differ. The picture below puts 5, 6 and 7 dots in rows as long as their largest base. Watch what is left over as `n` grows.

<figure data-figure="largest-base"></figure>

This holds for every such `n`, not only the three drawn, because `n = 1 × (n - 2) + 2`. A remainder must be smaller than the base. The largest base is then at least 3, so a remainder of 2 is allowed.

For `n = 4` the largest base is 2, and 2 is too big to be a digit there. That one number needs its own check.

<figure data-figure="smallest-n"></figure>

In base 2, 4 is `100`, which fails too. So every `n` from 4 up has a failing base. The function returns `false` without looking at `n`.

Some small numbers tried by hand would suggest the same answer, but they can't prove it. The largest base does.

This is O(1) time and O(1) space. At these limits the search was already fast, so little time is saved. What we gain is the reason: it now holds for any `n`, however large.
