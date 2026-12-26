## Hand out one number at a time

The rule is given: each number is the sum of the two before it. The hard part is doing no work twice, and returning exactly `n` numbers, even when `n` is 0.

The brute force turns the rule straight into a function that calls itself. To get the 6th number, it asks for the 5th and the 4th. Each of those asks for the two before it, and so on. The picture below shows every call, with the place it asks for.

<figure data-figure="from-scratch"></figure>

The 3rd number is asked for three times, just to reach the 6th. The calls grow about 1.6 times with each place. The 70th number alone would take hundreds of trillions of calls, far past the time limit.

The repeats are pure waste, because we build the list from the front. By the time we want a number, the two before it are already worked out. So keep those two in `a` and `b`, and add them once.

`a` is the number to hand out now, and `b` is the one after it. Hand out `a`, then move the pair one place along: `a` becomes the old `b`, and `b` becomes the old `a + b`. The picture runs `n = 7`, with a column for each number. Follow the arrows: they are the move.

<figure data-figure="two-names"></figure>

**Why it's correct.** At the start, `a` and `b` are the first two numbers. A move puts `a` on the next number, and `b` on the sum of the two before it, which is the rule itself. So `a` visits every number in order, with none skipped or repeated.

Both must change at the same moment. If you set `a = b` first, then `b = a + b` adds the new `a`, and 0, 1, 1 becomes 0, 1, 2. Python and JavaScript change the pair in one line. C++ and Java save the sum in `next` first.

**Stopping at n.** In Python the moving lives in a generator, a function that hands out one value each time it is asked, then pauses. `yield a` is the handing out. It never ends by itself, so the caller compares the length of the list with `n` before it adds a number. Our solutions in the other languages use a plain loop of `n` passes and fill the list directly.

Checking first matters most for the smallest `n`. The picture below puts the first number in before the loop, which looks harmless.

<figure data-figure="empty-list"></figure>

It breaks only when `n` is 0, which the test `no-numbers` catches.

**Cost.** Each number takes one addition, so the time is O(n). The returned list takes O(n) space, and beyond it we keep only two numbers. The 48th number is already 2,971,215,073, too big for a 32-bit integer, so C++ and Java use a 64-bit `long long` or `long`. The 70th is about 1.2 × 10^14, which fits.
