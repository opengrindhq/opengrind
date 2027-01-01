## Try every channel until nothing improves

A channel tells us when it opens. It doesn't tell us when the message gets to it. Taking the start time as the arrival goes wrong, as the picture below shows on three processes in a line. Watch process 2.

<figure data-figure="start-time-only"></figure>

A message that arrives early waits for the channel to open. One that arrives late finds it open and crosses at once. So it crosses at `max(arrival, t)`, the later of the two times.

Would it ever help to arrive later? The picture below compares the arrivals at one channel.

<figure data-figure="crossing-time"></figure>

It never helps. So one number for each process is enough: the earliest arrival known. The source has 0 and the others have none.

Now try each channel in both directions. Work out when the message would cross, and keep that time at the far end if it is earlier. Repeat until a whole pass changes nothing.

<figure data-figure="passes"></figure>

It is correct. After `k` passes, every process whose best route has `k` channels or fewer has its final time. But a badly ordered list may fix just one process in each pass. With `n` processes and `m` channels, that is O(n × m) time. For 100,000 processes in a line, it can be billions of tries. The arrivals take O(n) space.

## Settle the earliest arrival first

Most of those tries use a time that isn't final yet, or one that was used already. If we knew which time was final, we could try that process's channels once.

Call a process settled once its time is final and its channels have been tried. Among the processes not settled yet, the smallest time is final too. Every channel from a settled process has been tried. Any other way in must come from a process not settled yet, reached at that time or later. No channel takes the clock back, so that way can't be earlier.

So settle the process with the smallest time, try its channels, then take the next smallest. A min-heap, which keeps its smallest item in front, hands it over without a scan. This is Dijkstra's algorithm, with "the later of the two" in place of adding lengths.

The picture below runs the first example. Watch process 2: it gets 9 from the direct channel, then something better.

<figure data-figure="settle"></figure>

### Why it is correct, and what breaks it

The argument needs two facts. An earlier arrival never crosses a channel later, and crossing never takes the clock back. Taking the later of two times keeps both true.

A process's time can get better while its old entry is still in the heap. When that entry reaches the front, its time is higher than the best one, so skip it.

- **Taking the start time as the arrival.** On `early-channel-trap` it returns 2, not 5.
- **Adding the times.** A start time is a moment on the clock, not a length. On `example-1`, adding gives 8, not 5.
- **Stopping too soon.** The destination is done when it leaves the heap, not when it first gets a time. On `shortest-time-trap` its first time is 50, and the answer is 6.

If the source is the destination, it is taken out first, at 0. If the heap runs empty, no route exists, so return -1.

### Cost

Each process is settled once, so each channel is tried at most once from each end. That puts O(m) entries in the heap, and a heap step costs O(log m). The time is O((n + m) log m). The channel lists, arrivals and heap take O(n + m) space.
