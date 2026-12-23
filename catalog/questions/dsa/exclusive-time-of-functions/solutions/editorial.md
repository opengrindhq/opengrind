## Keep a stack of running calls and charge each gap to the top

A call's start and end tell you how long it lasted. They don't tell you how much of that time it spent waiting for the calls it made.

The simplest idea is to add up whole calls anyway: end minus start, plus one, because the end unit counts too. The picture below does that on the first example. Watch the red units.

<figure data-figure="whole-calls"></figure>

Eight units of time went by, but this version hands out 14. Function 0 was only waiting while the others ran, and it was paid for that time too.

### Give each stretch to one call

One CPU runs one call at a time. That is always the call that started last and has not ended yet. **So the time between two logs belongs to a single call, and nobody else can claim it.** Before the first call, or between two separate ones, nothing runs and nobody gets the time.

Calls end in the reverse of the order they started. A stack fits that: the newest call sits on top, and only the top is ever removed.

Keep one more number, `free`: the first unit of time not given out yet. Then read the logs in order.

- **A start at `t`:** the call on top ran up to `t`, so it gets `t - free`. If the stack is empty, nobody does. Push the new call and set `free` to `t`.
- **An end at `t`:** the call on top ran through unit `t`, so it gets `t - free + 1`. Pop it and set `free` to `t + 1`.

The picture below runs this on the same example. Each step fills in the columns of the timeline that the log settles. No column is ever filled twice.

<figure data-figure="one-owner"></figure>

A function may also call itself. Then it is on the stack twice, once for each call, and both add to the same total. The third example does this:

<figure data-figure="calls-itself"></figure>

### Why it's correct

Between two logs nothing starts or ends, so the stack doesn't change and its top runs the whole time. `free` only moves forward, past units already given out. So each unit goes to the one call that was running, or to nobody when none was.

The easy mistake is where to put `free` after an end. The end unit is used up, so the caller resumes at `t + 1`, not at `t`. The picture below makes that mistake on a small test, `child-then-parent`, where the answer is `[2, 1]`.

<figure data-figure="resume-early"></figure>

### Cost

With `L` logs, each one is read once and does at most one push or one pop. That is O(L) time. The stack holds at most one entry for each start log, and there is one total for each of the `n` functions, so the space is O(n + L).

Times reach a billion, but that costs nothing. We subtract times and never walk through them one unit at a time.
