## Keep the times of allowed calls

The limit must hold for any stretch of `window` seconds, wherever it starts. So one running count is not enough. We also need to know when each call ran.

A tempting shortcut is to cut time into fixed blocks of `window` seconds. Keep one count, and start it again at each new block. The picture below runs that idea with a limit of 2 calls in 10 seconds. Watch what the count forgets at second 10.

<figure data-figure="fixed-blocks"></figure>

Calls on the two sides of an edge never see each other. So up to twice the limit can run within one window. The stretch we check must end at the call itself, not at a fixed edge.

A correct way is to store the time of every allowed call. For a call at `time`, work out the cutoff, `time - window`, and count the stored times after it. But each call then reads everything stored. With 100,000 allowed calls, that is about 5 billion reads.

Most of that reading is wasted. Times never go down, so the cutoff never moves back. A time that is too old now is too old for every later call, so we can pass it for good.

The old times are also easy to find. Calls arrive in time order, so the oldest one still kept is always at the front. Move the front past every time at or before the cutoff. Stop at the first time after it, because everything behind it is at least as new.

What is left is the number of allowed calls in the window. If it is below `max_calls`, the call runs and its time joins the back. If not, the call is rejected and nothing is stored.

The picture below runs the fourth example. Watch the grey part grow to the right, and the front move with it.

<figure data-figure="moving-window"></figure>

Times join at the back and leave from the front, which is a queue. The stretch of time that moves forward with the calls is a sliding window. Together they are known as a sliding window log.

### Why it's correct

Every time passed was at or before some cutoff, and no later cutoff is smaller. So it could never count again. Every time still kept is after the cutoff, and it belongs to a call that ran. So the number kept is exactly the number the rule asks for.

Two near-misses break this:

- **Storing rejected calls too.** Allow 1 call in 4 seconds, and call at 0, 1, 2 and 4. At second 4 only the call at 0 ever ran, and it is 4 seconds old. The answer is `true`, but the stored times 1 and 2 would block it.
- **Keeping a call that is exactly `window` seconds old.** In the first example, the call at 0 no longer counts at second 10. Compare with `<=`, not `<`.

### Cost

One call can move the front past many times. But each time is stored once and passed at most once. Over the whole run that is O(1) per call on average, called amortized O(1).

The space is O(n) for `n` allowed calls, because this code moves an index and leaves the old times in the list. A real queue removes them, so it never holds more than `max_calls` times.
