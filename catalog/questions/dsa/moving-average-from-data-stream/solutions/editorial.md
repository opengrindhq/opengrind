## Add up the window on every call

Each call asks about a different group of values. The newest one is in, and an older one may be out.

The simplest way is to keep every value in a list. On each call, take the last `size` values, add them up, and divide by how many there are. This group of the latest values is called the window.

The picture below runs the fourth example, where `size` is 4. Each row of the grid is a call, and blue marks the values that call adds up. Compare each row with the one above it.

<figure data-figure="add-again"></figure>

The first three calls have fewer than four values, so they add up all they have. That is why we divide by the number of values added, not by `size`.

Every answer is right. But from one row to the next, almost all the blue cells are the same. Each call adds them up again from nothing.

A call takes O(size) time. With `size` at 10,000 and 10,000 calls, that is about 50 million additions. The list keeps all `n` values ever added, so the space is O(n).

## Queue with a running total

From one call to the next, the window changes very little. One value joins, and at most one leaves. Everything between them stays.

So we keep the total from the last call and change it. Add the value that joins, and take away the value that leaves.

To take a value away, we must know which one it is. It is always the oldest in the window, because values leave in the order they came. So keep the window in a queue, a line where values join at the back and leave from the front.

Each call does three things:

1. Add the new value to the back of the queue and to the total.
2. If the queue now holds more than `size` values, remove the front one and take it away from the total.
3. Return the total divided by the number of values in the queue.

The picture below runs the same example. Watch each row of the grid. Blue joins the total, red leaves it, and the grey values are not touched.

<figure data-figure="one-in-one-out"></figure>

A window of fixed length that moves along the values like this is called a sliding window. The total we carry along is a running total.

### Why it's correct

After every call, the total is exactly the sum of the queue, because each value joins and leaves both together. The queue is exactly the last `size` values, or all of them while there are fewer. So the division gives the average we want.

Three near-misses break this:

- **Dividing by `size` from the start.** With `size = 5` and a first value of 3, the average is 3. Dividing by 5 gives 0.6.
- **Never removing a value.** With `size = 2` and values 10, 20, 30, the last answer is 25. Averaging all three gives 20.
- **Removing one call too early.** Remove only when the queue holds more than `size` values. With `size = 1`, removing at exactly `size` empties the queue, and we divide by zero.

### Cost

A call adds one value and removes at most one, whatever the size. That is O(1) time per call. The queue never holds more than `size + 1` values, so the space is O(size).

In JavaScript, `shift` on a long array may move every value after the first, so that step isn't promised to be O(1). At 10,000 values it is still fast. An array of `size` slots, where each new value overwrites the oldest one, avoids it.
