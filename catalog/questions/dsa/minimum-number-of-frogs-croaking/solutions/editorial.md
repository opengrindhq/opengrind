## Give each letter to a frog waiting for it

The letters of several calls are mixed together, and nothing says which frog printed which letter. We have to work out how few frogs could have done it.

So act it out. Keep a list of frogs, and for each one, the letter it prints next. For every letter of the string, look through the list for a frog that is waiting for it. That frog prints it and moves on. A frog that prints `k` is free, so it waits for a `c` again.

If nobody is waiting, there are two cases. A `c` can start a new call, so bring in a new frog. Any other letter belongs to no call, so return -1. At the end, a frog still partway through its call also means -1.

The picture below runs this on the fourth example. Watch the second `c`: frog A is mid-call, so frog B has to come in.

<figure data-figure="timetable"></figure>

This never brings in too many frogs. A new one comes only when all the others are mid-call at that same moment. Those are all different frogs, so any plan needs that many.

The cost is the search. With `f` frogs in the list, each letter may look at all of them. That is O(n · f) time and O(f) space. A string of 100,000 letters can need 20,000 frogs, which makes about a billion looks.

## Count the frogs at each stage

Look again at the step where both frogs were waiting for `o`. It made no difference which one printed it. Either way, one frog then waits for `a` and one still waits for `o`.

So we never need to know which frog is which, only how many are waiting for each letter. Four counts are enough: frogs waiting for `r`, `o`, `a` and `k`. Each letter changes them in one of three ways.

- A `c` starts a call: one more frog waits for `r`.
- An `r`, `o` or `a` moves one frog from its count to the next.
- A `k` ends a call: one frog leaves the counts and is free.

The four counts add up to the frogs mid-call right now. The answer is the largest that total ever gets. It can't be fewer, because those frogs are all calling at once. It needn't be more: a `c` that sets no new high can go to a frog that has already finished a call.

The picture below runs the counts on the same string. Follow one frog moving to the right, and watch the total under each letter.

<figure data-figure="stages"></figure>

The answer is the highest total, 2, not the last one, which is always 0 for a good string.

### Two checks for a broken string

The first check is at the end: the total must be back at zero. The second example, `croakcroa`, stops before its last `k`. It also shows a free frog calling again: the second `c` brings the total back to 1, which is no new high.

<figure data-figure="cut-short"></figure>

The second check is at every letter: before a frog moves, its count must not be zero. It is tempting to skip this, add one for each `c`, take one away for each `k`, and look only at the end. On `ocroak` that goes wrong.

<figure data-figure="too-early"></figure>

The right code stops at that first `o`. No frog is waiting for an `o`, so it returns -1 at once.

### Cost

Each letter changes at most two counts and the total, so this is O(n) time. The counts are four numbers however long the string is, so it is O(1) space.
