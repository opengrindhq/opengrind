## Check every moment

Joining everyone isn't enough. The network can reach every user and still have two of them too far apart. So we need the greatest distance between any two users.

One user's view doesn't give it. Start at a user, `s`, and visit everyone one connection away, then everyone two away, and so on. This is a breadth-first search. It reaches nearer users first, so the last user it reaches is the farthest from `s`. Other pairs may still be farther apart, so every user must take a turn as the start.

If a search ends before reaching everyone, the network is in pieces. The code then returns `n`. No shortest path is that long, so `n` is always over the limit.

Now we need the first good moment. The network changes only when a connection is made, so the connection times are the only moments to check. Sort them, add one connection at a time, and measure again after each.

The picture below runs this on a small example, with three users and `k = 1`. Watch the last column. One bad start is enough to fail a network, but a good network needs every start to pass.

<figure data-figure="each-moment"></figure>

This is correct, but every new connection means measuring from scratch. With 2,000 connections and 100 users, that is up to 2,000 measurements of 100 searches each. The time is O(m × n × (n + m)) for `m` connections, and the space is O(n + m).

## Search the timestamps

A new connection can make a path shorter, but never longer. The old paths are all still there. So once the network is good, it stays good.

That means the sorted times are in two parts: first the ones that aren't good, then the ones that are. We want the first time in the second part. Measuring one time in the middle tells us which side to throw away:

- **Not good:** every earlier network has fewer connections, so none of them is good either. Drop the middle time and all before it.
- **Good:** every later time is good too, but not the first. Drop the later ones and keep the middle one, since it may be the answer.

Halving a sorted line like this is called binary search. Measure the whole network first. If it isn't good with every connection made, it never was, and the answer is -1.

The picture below runs this on the example with five users. Watch how much of the line each measurement crosses out.

<figure data-figure="halve-moments"></figure>

### Why nothing is missed

`hi` starts on a good time, and only ever moves onto a good time. `lo` only moves past times that aren't good. When they meet, that time is good and everything before it isn't.

Connections that share a time cause no trouble. Say the first few of them already make a good network. Then the whole time is good too, and we return that same time.

The limit itself is allowed. Take five users in a line, with `k = 4`. The two ends are exactly 4 apart, so the line is good. A check for "below `k`" returns -1 there, but the answer is 8.

### Cost

One measurement searches from each of the `n` users, and a search takes O(n + m). Halving needs about log m measurements, so the time is O(log m × n × (n + m)), plus the sort. For 2,000 connections that is at most 12 measurements, not 2,000. The sorted connections and each user's list of neighbours take O(n + m) space.
