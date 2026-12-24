## Count the bookings at every start time

The times run up to a billion, and a new booking can land anywhere. We can't check every moment. So where can the busiest one be?

Think of the bookings as bars over a time line. The number of bars overhead goes up only where a booking starts. Everywhere else it stays the same or drops. So the largest number is always reached at some booking's start.

That gives a simple plan. Keep every booking. After each new one, go to each start and count the bookings that cover it. Return the largest count.

A booking `(s, e)` covers a moment `p` when `s <= p < e`. The second sign is strict, because the end is not part of the booking.

The picture below adds 4 to 8, then 0 to 4, then 2 to 6. Watch how each call counts every start again.

<figure data-figure="every-start"></figure>

The new start alone is not enough. Book 5 to 10, then 0 to 20. Only one booking covers 0, but two cover 5.

With `n` bookings, one call checks `n` starts against `n` bookings. That is O(n²) time per call and O(n) space. At 400 bookings, the last call alone makes 160,000 checks.

## Sweep the starts and ends in time order

From one start to the next, most of the bars overhead are the same. Yet we count them all again.

Write down only what changes. A booking adds 1 at its start and takes 1 away at its end. The picture below turns each new booking into those two changes and keeps them all in time order.

<figure data-figure="two-changes"></figure>

Now add the changes up from left to right. At any time, the total is the starts so far less the ends so far. That is exactly the number of bookings still running. So the largest total is the answer. Walking along the events in time order like this is called a sweep line.

The picture below runs it on the same three bookings. Compare the total with the bars over the shaded time.

<figure data-figure="sweep"></figure>

The list stays between calls, because no booking ever leaves. The total and the largest total start again from 0, because the new booking can raise the count anywhere along the line.

### When a start and an end fall together

At a shared time, the end must be added first. The old booking has left by then, so the two never overlap.

The sort does this for us. Each change is a pair, `(time, change)`, and at equal times -1 comes before 1. The picture below puts the start first instead.

<figure data-figure="tie"></figure>

It returns 2 for two bookings that only meet. The test `back-to-back-chain` catches the same mistake.

### Cost

With `n` bookings there are `2n` changes. Sorting them takes O(n log n) time per call, and the walk takes O(n). The list takes O(n) space.

The list was already in order before the two new changes, so a full sort does more than it must. Putting each one straight into its place takes O(n). So does an ordered map from each time to its net change, since the walk still visits every time. Each call is then O(n). For 400 bookings, the sort is fast enough and simpler to write.
