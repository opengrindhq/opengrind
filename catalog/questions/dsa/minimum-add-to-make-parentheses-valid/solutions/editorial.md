## Remove matched pairs

You can insert a bracket almost anywhere, so there are many ways to fix a string. The hard part is knowing which brackets need help at all.

Start with those that don't. An opening bracket right next to a closing one is a finished pair. It needs no insertion, and nothing is caught inside it. Cut it out, and the answer for the rest doesn't change.

Cutting one pair can bring two more brackets together. So keep going until no `()` is left.

The picture below runs this on `(())))((`, the fourth example. Watch the outer pair: it can only be cut once the inner one is gone.

<figure data-figure="remove-pairs"></figure>

What is left has no `(` standing right before a `)`. So any closing brackets come first, and any opening ones after them. None can pair with another. Each needs one inserted partner, so the answer is the number of brackets left.

### Cost

Each pass scans the string. A deeply nested string loses only one pair per pass, so there can be `n / 2` passes. That is O(n²) time. The shortened copy takes O(n) space. It is fast enough for 1000 brackets, but it reads the same brackets again and again.

## Running balance

We don't need to cut anything. When we reach a closing bracket, one question settles it: is an opening bracket still waiting for a partner?

- **One is waiting.** The two pair for free.
- **None is waiting.** We must insert an opening bracket before this one.

All opening brackets look the same, so it doesn't matter which one pairs. We only need to know how many wait. That number is often called the running balance.

So keep two counts, `waiting` and `inserted`. The picture below walks the same string. Watch the third closing bracket: it arrives when nothing is waiting, and so does the fourth.

<figure data-figure="balance"></figure>

At the end, each bracket still waiting needs a closing bracket after it. The answer is `inserted + waiting`.

### Why it's the fewest

When a closing bracket finds nothing waiting, the string up to there has more closing brackets than opening ones can cover. No choice of pairs avoids that insertion. The same holds from the other end for the opening brackets left waiting.

So every insertion we count is forced. Making them all gives a valid string, so the count is also enough.

### The traps

**Comparing totals.** The string in the picture has four brackets of each kind, so the totals match. It still needs 4 insertions, because order matters. The shortest case is `)(`: the totals say 0, but the answer is 2.

This is also why `waiting` must never go below zero. If it did, a later `(` would seem to pair with an earlier `)`.

**Forgetting the end.** On `((((((` no closing bracket ever comes, so `inserted` stays 0. All six brackets are still waiting, and the answer is 6.

### Cost

Each bracket is read once, with constant work, so this is O(n) time. Two counts are all we store, so it is O(1) space.
