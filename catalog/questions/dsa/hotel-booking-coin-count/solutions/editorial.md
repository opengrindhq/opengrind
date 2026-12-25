## One pass, one counter

The list says which rooms are booked and freed, but the question asks only for coins. How much about the rooms do you have to remember?

### Follow every room

The plain way acts out the whole list. Keep a set of the rooms that are booked now. On a `+`, put the room in the set and add a coin. On a `-`, take the room out.

The picture below does this on the first example. Watch which queries make a cell turn green.

<figure data-figure="rooms"></figure>

This is correct, and it is not slow. Each query costs one change to the set, so `n` queries take O(n) time. There are only 260 rooms, 10 floors of 26 letters, so the set stays small too. But look at what the set is for: nothing ever reads it to decide on a coin.

### What the set never told us

A coin comes in exactly when a query starts with `+`. So the answer is the number of `+` queries, and the rooms can be ignored.

The picture below reads the same list this way. The room part of each query stays grey, because the code never reads it.

<figure data-figure="signs"></figure>

Both ways read every query once, so this one is no faster in O(n) terms. What it saves is the set, and the chance of a mistake in keeping it right.

### Why it's correct

A `+` could only fail to earn a coin if its room were already booked. The list is valid, so that never happens: every `+` is a real booking and earns one coin. A `-` earns nothing and takes nothing back. So the two numbers always match.

If the list could hold a bad query, such as booking a room twice in a row, this would no longer be true. Then you would need the set.

### Two counts that go wrong

Both mistakes below are right on a list that books each room once and frees none. The picture runs them on the third example, which catches them both. It books and frees one room twice, then another room once.

<figure data-figure="wrong-counts"></figure>

Counting every query pays you for freeing a room. Counting different rooms forgets that a room can be booked again, and that each booking pays.

A third slip is to subtract a coin on every `-`. That gives the number of rooms still booked at the end, which is 0 here, not the coins earned.

### Cost

The code looks at one character of each query, so the time is O(n) for `n` queries. It stores one counter, so the space is O(1).
