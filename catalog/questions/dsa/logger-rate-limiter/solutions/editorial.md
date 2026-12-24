## Scan every earlier print

A message is not blocked by the last call, or even by its own last call. Only a print blocks it, and only a print of the same message. So we need to remember what printed, and when.

The simplest way is to keep a list of every print, with its time and its message. When a call arrives, read the list from the oldest print. If one has the same message and is less than 10 seconds old, hold the call back. If none does, print the message and add it to the end of the list.

The picture below runs the fourth example, one call per step. Watch the brace: it covers every print the call had to read.

<figure data-figure="read-all"></figure>

Every answer is right, but the list only grows. By the last call, the print of `foo` at 0 is 12 seconds old. It can never block anything again, yet the call still reads it.

With `p` prints so far, a call takes O(p) time, and the list takes O(p) space. If 10,000 calls all print, that is about 50 million reads.

## Remember when each message last printed

Take one message and look at its prints. The latest one blocks it the longest, because it came last. If the latest print is 10 seconds old or more, every earlier print is older still.

So the last print alone decides. We store one time for each message and forget the rest.

When a call arrives, look up its message:

- No stored time: the message never printed, so print it.
- Stored less than 10 seconds ago: hold it back, and leave the stored time alone.
- Stored 10 or more seconds ago: print it, and store the new time over the old one.

The picture below runs the same example. Each message has its own row of seconds. Watch what happens when a call lands on a blue cell, and what happens to the stored time.

<figure data-figure="last-only"></figure>

The stored times sit in a hash map, which finds the value for a key in one step on average. Here the key is the message and the value is the second it last printed. No call reads a list any more.

### Why it's correct

The stored time changes only when a message prints, so it is always the time of that message's latest print. If that print is less than 10 seconds old, the rule holds the call back. If it is not, no earlier print can block the call either. Each message has its own entry, so one message never blocks another.

Three near-misses break this:

- **Waiting for more than 10 seconds.** Print `ping` at 100 and send it again at 110. Exactly 10 seconds have passed, so it prints. Hold back with `< 10`, not `<= 10`.
- **Storing the time of a held-back call.** In the picture, `foo` at 6 is held back. If we stored 6, `foo` at 10 would look 4 seconds old and be held back too. But it should print.
- **One stored time for the whole logger.** Send `a` at 1 and `b` at 2. The print of `a` would block `b`, a different message.

One more trap is in the code. A message can print at second 0, so check whether a time is stored, not whether it is above zero.

### Cost

A call does one lookup and at most one write. That is O(1) time on average.

The space is O(d), where `d` is the number of different messages that have printed. Repeats of a message add nothing.
