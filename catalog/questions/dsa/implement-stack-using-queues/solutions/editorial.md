## Two queues, move on each pop

A stack must hand back the newest value. A queue only hands out its oldest. So the value `pop` needs is at the back of the queue, and we can only take from the front.

The direct way is to clear the path. Keep all the values in one queue, `q1`, with the oldest at the front. On a `pop`, move the older values to a second queue, `q2`, until one value is left in `q1`. That one is the newest, so take it.

Then swap the two queues, so that `q1` holds the rest again. The older values crossed in order, so they are still oldest first.

`top` does the same, except that the newest value must stay. So it moves across last, behind the others.

The picture below runs the two pops and the `top` of the third example. Watch how often 4 has to move.

<figure data-figure="move-aside"></figure>

Every answer is right, but each read moves the older values again. With `n` values held, `pop` and `top` take O(n) time. `push` and `empty` take O(1). The two queues hold each value once, so the space is O(n).

## One queue, rotate on push

Each read above puts the values back oldest first, so the next read has the same work to do. If the queue were kept newest first, `pop` and `top` would only need the front.

A new value can only join at the back. But we can move every older value behind it. Take a value from the front, add it at the back, and repeat once for each older value. This is called rotating the queue, and it needs no second queue.

The picture below runs the same example. Follow the green value from the back to the front. Then watch the pops: nothing else moves.

<figure data-figure="rotate"></figure>

### Why it's correct

After every push, the queue is in stack order, newest first. That is true for a single value. When a new value arrives, the older ones go behind it one by one, and their own order doesn't change. So the new value is first and the rest are still newest first.

A `pop` removes the front, and what remains is still newest first. So the front is always the top of the stack.

The number of moves matters. With `n` values in the queue after the add, exactly `n - 1` must move. One move more sends the new value to the back again.

Another trap is to save the last pushed value and return it from `top`. The picture below runs that on pushes of 4 and 8. Watch the saved value when 8 is popped.

<figure data-figure="stale-top"></figure>

There is nothing to save. The front of the queue already holds the answer.

### Cost

A `push` moves every older value once, so it takes O(n) time with `n` values held. `pop`, `top` and `empty` take O(1). The queue holds each value once, so the space is O(n).

Neither version is cheap for every call. The first pays on each `pop` and `top`, the second on each `push`. Every value popped was pushed first, so pushes are never fewer than pops, and `top` can be called many times between them. Rotating on `push` is the better choice when the stack is read often. If a program pushes many values and seldom reads them, two queues do less work.
