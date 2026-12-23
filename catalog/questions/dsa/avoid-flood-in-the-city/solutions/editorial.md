## Scan for the next free dry day

A dry day can empty only one lake. On that day several lakes may be full, and nothing yet says which one matters.

A fixed rule sounds tempting, such as "empty the lowest-numbered full lake". The picture below tries it. Watch day 3, just after the dry day.

<figure data-figure="too-early"></figure>

The rule emptied lake 1, but lake 2 was the next to get rain. Emptying the lake filled last fails too, on `trap-latest-lake`. Neither the number nor the age of a lake says when it rains again.

So **don't choose on the dry day**. Leave it open. When a lake rains again, we know exactly what it needed: a dry day after its last rain and before today. Look back and claim one.

Often several dry days fit. Take the earliest one that nobody has claimed. The picture below does this on the fourth example. Watch day 6, where lake 1 could use day 3 or day 5.

<figure data-figure="look-back"></figure>

Lake 1 took day 3, and that kept day 5 open. Lake 2 filled on day 4, so day 5 was the only dry day it could use.

A dry day that nobody claims still needs a positive number. We write one more than the largest lake in `rains`. That lake never rains, so drying it is harmless.

### Why the earliest day is safe

We handle repeat rains in the order they happen. Say this rain could use an early open day or a later one. Every repeat rain still to come happens after this one, so both days are before it. The only way a day can fail that rain is by being too early, before its lake was filled. So any later rain that could use the early day could use the later one too. Giving away the early day never hurts.

### When no day is left

Sometimes the search finds no open day. Test `crossed-windows` is `rains = [5, 6, 0, 5, 6]`. Lakes 5 and 6 both need day 2. Lake 5 rains again first and claims it, so lake 6 finds nothing.

Because every earlier choice was safe, no other plan would have worked. Return an empty list.

### Cost

Each repeat rain may walk over most of the list. With 100,000 days that can pass a billion steps. This is O(n²) time, and O(n) space for the plan, the used days and the last rains.

## Match each repeat rain to the earliest free dry day

The walk wastes its time on rain days and on days already claimed. A claimed day never opens again, so no later search needs to stop there.

First, put the dry days in their own list. It is already in order, so binary search finds the first one after the lake's last rain.

Then skip the claimed ones. Give each place in the list a pointer. An open place points to itself, and a claimed one points to the place after it. A search follows the pointers until a place points to itself. One extra place at the end means no dry day is left.

Each search also leaves shortcuts. When it stands on a claimed place, it makes that place point where the next one points, and jumps there.

The picture below runs the fourth example again. Watch the last day: lake 3 starts at a claimed day, and one jump takes it past two.

<figure data-figure="jumps"></figure>

Every lake gets the same dry day as before, so the plan is the same. Claimed places joined by pointers form a group that leads to one open place. Keeping groups this way is called union-find.

There is one more check. The day found may come after today's rain, which is too late to help. On `dry-after-rain` the only dry day comes last, and the answer is empty.

### Cost

Each repeat rain does one binary search, in O(log n) steps. Following the pointers costs O(log n) on average too, because the shortcuts keep the paths short. The total is O(n log n) time. The dry days, pointers, plan and last rains take O(n) space.
