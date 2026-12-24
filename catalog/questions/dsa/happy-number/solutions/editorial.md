## Remember every value

If the chain reaches 1, you stop and say yes. The hard part is saying no. A chain that never reaches 1 gives no signal: you could follow it for ever.

But it can't keep finding new values. The largest `n` has ten digits, and no allowed `n` has digit squares that sum to more than 730. So after one round every value is 730 or less, and sooner or later one must come back.

A value that comes back settles it. The same number has the same digits, so it always leads to the same next number. From there the chain repeats what it already did, for ever, without meeting 1.

So write down each value in a set, a collection that answers "is this one in here?" in about constant time. Stop at 1, or at a value that is already in the set.

The picture below runs this from 4. Watch the last step, where the arrow closes the loop.

<figure data-figure="remember"></figure>

### The trap: stopping too early

The repeat is what makes "no" safe. A fixed number of rounds is not. The hidden test `six-rounds` starts from 1111111 and needs six rounds to reach 1, so giving up after four answers false.

A sum that gets smaller proves nothing either. In `smaller-than-start-trap`, 200 drops to 4, and you have just seen where 4 goes.

### Cost

A round reads each digit once, and `n` has about log n digits. After the first round the values have at most three digits, and a value comes back or 1 appears within 20 rounds in all. So the first round decides the time: O(log n).

The set holds at most 20 values, whatever `n` is, so it is O(1) space. It is still a set to keep. Can we notice the repeat without it?

## Fast and slow walkers

Think of two runners on a track. If the track is a loop, the faster one catches the slower one from behind. If it has an end, the faster one gets there first.

The chain is that track. `slow` starts on `n`, and `fast` starts one value ahead. Each round, `slow` moves one step and `fast` moves two. Stop when `fast` is on 1, or when both are on the same value.

The picture below runs it on the same loop from 4. Watch the row of boxes: it counts how far ahead `fast` is.

<figure data-figure="meet"></figure>

This is known as fast and slow pointers, or Floyd's cycle detection, or the tortoise and the hare.

### Why they must meet

Each round, `fast` gains exactly one step. So its lead takes every size in turn and can't skip one. Once both are on the loop, a lead of a whole number of laps puts them on the same value. That comes at most one lap after `slow` enters the loop.

A chain that reaches 1 has no other loop to be caught in. `fast` is ahead, so it lands on 1 first, as the picture below shows from 7. And 1 leads only to 1, so `fast` can't jump past it: a second step from 1 stays there.

<figure data-figure="reach-one"></figure>

The trap is the start. If both walkers begin on `n`, they look as if they have met before anyone moves. The first example, `seven`, then answers false.

### Cost

The walkers do about three rounds' work for each step `slow` takes, and `slow` takes fewer than 20. As before, only the first round depends on the length of `n`: O(log n) time. Two numbers are all we keep, so it is O(1) space, with no set.
