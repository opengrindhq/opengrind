## Sweep the events in time order with each user's return time

Counting is easy for `ALL` and for id tokens. `HERE` is the hard one: it depends on who is offline at that moment, and the log only says when people left.

### Search the log for every HERE

The simplest way answers that from scratch. For each `HERE` message and each user, search the whole log for an offline event that covers the message's time.

That is correct, and with 100 events it is fast enough. But it reads the whole log again for every user and every `HERE`. That is O(n² × u) time, for `n` events and `u` users. It also spreads the rules about time over the whole search.

### Put the log in time order

If we handle events as they happen, each `HERE` only depends on what we have already seen. So sort the log by time. The times are text, so turn them into numbers first: as text, `"100"` comes before `"90"`.

Two events can share a time. Then a status change comes before a message, so sort by time first and put `OFFLINE` ahead on ties. The picture below does this to the fourth example.

<figure data-figure="in-order"></figure>

### One number per user

A user who goes offline at `time` is back at `time + 60`. So we never need a list of who is offline, or a separate event for coming back. We keep one number per user: the time they are online from. It starts at 0.

**A user is online when that number is at most the time now.** Look at both ends of the bar below.

<figure data-figure="stretch"></figure>

### Go down the log once

Now take the events in order:

1. `OFFLINE` sets that user's number to `time + 60`.
2. `ALL` adds one to every tally.
3. `HERE` adds one to each user whose number is at most the message's time.
4. An id message adds one per token, without looking at anyone's number.

Step through the same example. Watch the two `HERE` rows: each skips a different user.

<figure data-figure="replay"></figure>

Going through events in time order while keeping the current state is called an event sweep.

### Why it is correct

When a message is handled, every offline event at or before its time has been handled, and no later one has. A user can only go offline while online, so their newest offline event is the only one that can still matter. Its return time is the number we hold.

The tie rule is part of that argument. If we sort by time alone, a message can run before an offline event at its own time. The picture below shows it on two events.

<figure data-figure="wrong-tie"></figure>

The other end is easy to miss too. In the second example user 1 leaves at 20 and `HERE` arrives at 80. They are back at exactly 80, so they count. A test of `<` in place of `<=` skips them.

### Cost

Sorting takes O(n log n) time. An `ALL` or `HERE` message then visits every user, and an id message visits each of its tokens. With `m` tokens in total, that is O(n log n + n × u + m) time.

The tallies and return times take O(u) space, and the sorted copy of the log takes O(n).
