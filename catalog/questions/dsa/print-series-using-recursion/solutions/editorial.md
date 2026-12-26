## Walk down, then back up

The arithmetic is easy. The hard part is that most values appear twice, and a value alone doesn't say which way to go next. In `8, 5, 2, -1, 2, 5, 8`, the first 2 is followed by −1 and the second by 5.

With loops, we would write two: one that goes down and one that comes back up. Each value takes one step, so that costs O(n / k) time. It is already as fast as possible, because every value must be written. But the question forbids loops.

So let a function do the repeating. A function that calls itself is recursive. Each call writes one value, then hands the rest of the series to a new call. That saves no time. It replaces the loops.

The call must know its direction, so we pass a flag, `falling`, beside the value `x`:

- **Going down** (`falling` is true): write `x`. If `x` is above zero, call again with `x - k`. Otherwise `x` is the bottom, so call again with `x + k` and `falling` set to false.
- **Climbing** (`falling` is false): if `x` is past `n`, stop. Otherwise write `x` and call again with `x + k`.

The picture below runs the smallest example, `n = 1` and `k = 1`. Watch each call hang under the one that made it, waiting for it to finish.

<figure data-figure="nested-calls"></figure>

The next picture runs the first example. Watch the flag at the two 2s: it is true at the first and false at the second.

<figure data-figure="walk"></figure>

### Why it's correct

The descent always ends, because each call takes `k` away and `k` is at least 1. The first value that is zero or negative is written by the call that turns. The next call starts at `x + k`, so the bottom appears once.

The climb adds back the same `k`, the same number of times. So it lands exactly on `n`, whether or not `k` divides `n`. The call after that is past `n` and writes nothing.

### The trap at zero

When `k` divides `n`, the bottom is exactly 0. It is tempting to turn only on a negative value. The picture below does that with `n = 6` and `k = 3`.

<figure data-figure="past-zero"></figure>

It returns `[6, 3, 0, -3, 0, 3, 6]`, but the answer is `[6, 3, 0, 3, 6]`. Zero is not positive, so the test must be `x <= 0`.

### Cost

The descent takes `n / k` steps, rounded up, and the climb takes as many again. With `n` itself, that is `2 × ceil(n / k) + 1` values, one per call, and one last call that writes nothing. So the time is O(n / k), and the list takes O(n / k) space.

The calls take O(n / k) space too, because each waits for the next. With `n = 3000` and `k = 1`, 6,002 calls are open at once. Python stops at about 1,000 by default, so the Python code raises that limit first. The two loops would not need this extra memory.
