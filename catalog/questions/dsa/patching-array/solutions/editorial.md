## Keep every sum we can make

We could add any number at all, up to about two billion. We need to know which ones are worth adding.

Start with what the list already gives. Put its numbers in one at a time, and keep a set of every sum up to `n`. A new number `x` keeps all the old sums. It also makes `x` on its own, and `x` on top of each old sum.

When the list is used up, look for the first number missing from the set. Call it the **gap**. Nothing we have can make it, so we must add something. Add the gap itself, update the set, and look again. The next part shows why the gap is the right number to add.

The picture below does this for `nums = [1, 4]` and `n = 10`. Watch the marker at the first gap.

<figure data-figure="every-sum"></figure>

This is correct, but the set can hold every number up to `n`. With `n` near two billion, it doesn't fit in memory. It takes O(n · (m + log n)) time, where `m` is the length of the list, and O(n) space.

## Keep only the first gap

Look at the sums below the gap. All of them can be made, because the gap is the first one that can't. So we don't need the set: one number, `missing`, describes them all.

What does one more number do to that stretch? The picture below starts with the sums 1 to 3, so the gap is 4. It then tries a number below the gap, the gap itself, and one above it.

<figure data-figure="one-more"></figure>

A number `x` no bigger than `missing` moves the gap to `missing + x`. A bigger one leaves the gap open.

That decides every step. The list is sorted, so look at its next number. If it is at most `missing`, use it: it moves the gap for free. Otherwise add `missing` itself, and the gap doubles. Stop when `missing` is above `n`.

The picture below runs this on the same list. Watch each number colour a whole stretch of sums at once.

<figure data-figure="first-gap"></figure>

### Why it adds the fewest

We add a number only when we have to. Every unused list number is bigger than the gap, so none of them can help make it.

The added number must be at most `missing`, or the gap stays open. Of those, `missing` itself moves the gap furthest. Being further never hurts: every number that could be used before can still be used. Always taking the choice that reaches furthest is called a greedy method.

### Traps

**Refusing a number equal to the gap.** With `<` in place of `<=`, the list `[1, 2, 4, 8, 16]` with `n = 40` adds a 1 it already has. It returns 2, and the answer is 1.

**Ignoring the list.** Doubling from 1 until we pass `n` adds 1, 2, 4 and 8 for `[1, 4]` with `n = 10`. That is 4 numbers, but the list gives two of them for free.

**A 32-bit gap.** `missing` can reach 2³¹ or more, which doesn't fit a signed 32-bit integer. C++ and Java need a 64-bit one.

### Cost

Each step uses a list number or doubles the gap. There are at most `m` steps of the first kind. The gap starts at 1, so at most 31 doublings take it past any `n` below 2³¹. That is O(m + log n) time. We store three numbers, so it is O(1) space.
