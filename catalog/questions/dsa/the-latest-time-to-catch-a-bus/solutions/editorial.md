## Try each minute, from the last bus back

You want to arrive as late as you can. But the later you come, the more people are ahead of you, and the last bus may fill up before your turn.

For any one minute, we can find out. Put yourself in the queue at that minute and fill the buses in order. Each bus takes the earliest people waiting, until it is full. If your place in the queue is among those who got on, the minute works.

So start at the minute the last bus leaves and go back one minute at a time. Skip a minute that a passenger already uses. The picture below does this on example 4. Watch which minutes fail, and why.

<figure data-figure="each-minute"></figure>

It is correct, because the first minute that works is the latest one. But every free minute sorts the queue and fills all the buses again. With `n` buses, `m` passengers and `k` minutes tried, that is O(n log n + k · (n + m log m)) time. Times go up to a billion, so `k` can be huge. The space is O(n + m).

## Board in departure order, then step back

Look at the minutes that failed. Minutes 12 and 10 were free, but both came after passenger 9, who got the last seat of the last bus. Before passenger 9, every minute failed only because it was used.

So one passenger decides everything: **the last one to get on the last bus.** We can find them by filling the buses once, without you in the queue.

Sort the buses and the passengers. Take the buses in order, and let each one take the earliest people waiting. One position moves along the buses and another along the passengers, and neither goes back. This is called **two pointers**. In the picture below, each step is one bus.

<figure data-figure="fill"></figure>

The last bus is full, and passenger 9 took its last seat. Now go back from there, one minute at a time, until a minute is free.

<figure data-figure="step-back"></figure>

The last bus may also leave with a seat empty. Then nobody can stop you, so start from its departure minute instead. That is example 2.

<figure data-figure="seat-left"></figure>

If a passenger arrives at that very minute, step back from there in the same way.

### Why it works

Arrive after the last passenger who got on a full last bus, and everyone who got a seat is still ahead of you. All the seats go to them.

Arrive just before a passenger who got on, and you stand where they stood. The same people are ahead of you, so you get the seat they had. Everyone we step past got on, so the first free minute always has a seat.

### The traps

- **Trusting the last bus.** With `buses = [10, 20]`, `passengers = [5, 6]` and one seat, passenger 6 fills the bus at 20. The answer is 4, not 20.
- **Stepping back only once.** In example 3, passengers use minutes 5, 4, 3 and 2. One step back from 4 gives 3, which is used too. It takes a loop to reach 1.
- **Stepping back from the wrong passenger.** In example 4, passenger 11 arrives before the last bus leaves but gets no seat. Going back from 11 gives 10, which is too late.

### Cost

Sorting takes O(n log n + m log m) time. Filling the buses looks at each bus and each passenger once. Stepping back passes each passenger at most once. So sorting is the largest part. The sorted copies and the set of used minutes take O(n + m) space.
