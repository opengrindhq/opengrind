## Fix the first break, then scan again

Here one `(` needs two `)` side by side. So a `)` can fail in two ways: it has no second `)` next to it, or its pair has no `(` in front. The hard part is counting both without mixing them up.

Start with a direct repair. Read from the left until something breaks the rule. Only two things can:

- **A `)` stands alone.** Insert a `)` beside it.
- **A pair `))` has no `(` waiting for it.** Insert a `(` in front.

Then read again from the start. When a scan finds no break, each `(` still waiting needs `))` at the end.

The picture below repairs `)))(()())`, the fourth example. Watch the grey brackets, which are the ones each scan reads.

<figure data-figure="rescan"></figure>

The third `)` needs two fixes: a `)` beside it, then a `(` in front.

### Cost

Each fix restarts the scan and copies the string. There can be about as many fixes as brackets, so that is O(n²) time. The copy takes O(n) space. On 100,000 random brackets it is far too slow.

## Count the waiting opening brackets in one pass

A fix never changes the brackets before it. After the fix, the scan would pass them in the same way and arrive with the same `(` waiting. So we can pay for the fix and keep going.

All waiting brackets look the same, so we only need to know how many there are. Call that number `opens`. Then read the string in pieces:

- **`(`** costs nothing yet. It waits, so `opens` goes up by one.
- **`))`** uses up a waiting `(` for free. If none waits, it costs 1, for a `(` in front.
- **`)` alone** costs 1 for the second `)`. It uses up a waiting `(` too. If none waits, it costs 2.

At the end, each `(` still waiting costs 2.

The picture below runs this on the same string. Watch the two `)` that stand alone. The first finds nothing waiting, and the second finds a `(`.

<figure data-figure="one-pass"></figure>

This is a greedy scan: it settles each piece the moment it is read.

### Why it's the fewest

- A `)` alone has no `)` on either side left to pair with. One must be inserted.
- A pair that finds nothing waiting has more pairs up to that point than `(` to serve them. One `(` must be inserted before it.
- A `(` left at the end has no pair to use, so it needs two `)`.

Using a waiting `(` is also safe. Inserting a new one instead costs 1 now, and saves at most 1 later.

### The traps

**Comparing totals.** On `)()` there is one `(` and two `)`, so the totals fit. But the first `)` comes too early, and the answer is 3.

**Charging 1 for a `)` alone when nothing waits.** On `)` that returns 1. But `()` still isn't balanced, and the answer is 2.

**Looking past the end.** The last `)` may have no next character. Check `i + 1 < n` before reading it.

### Cost

Each step moves forward by one or two brackets and does constant work, so this is O(n) time. It stores a few numbers, so it is O(1) space.
