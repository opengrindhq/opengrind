## Walk the loop for each query

A query can be minute 1,000,000,000, and by then the train has gone round many times. But every loop is the same. So only one thing matters: how far into its loop the minute falls. That is the remainder, `t = q % loop`, where `loop` is the length of one loop in minutes.

Now follow the train from its first stop. If the stop is shorter than the minutes left, it is over by then. Take its wait away and go to the next stop. Otherwise the train is still there.

The picture below does this for the first example, whose loop has six stops. Watch each query start again from the first stop.

<figure data-figure="walk"></figure>

It is correct, because it follows the route exactly. But a query late in the loop walks past almost every stop. For `n` stations and `q` queries that is O(n · q) time and O(n) space. With 100,000 of each, it can be 20 billion looks, which is too slow.

## Stop start times and search

The walk adds up the same waits for every query. The minute a stop begins doesn't depend on the query, so work it out once.

Each stop begins right after the last minute of the one before it. So one addition per stop gives every first minute. Running totals like these are called prefix sums. The picture below builds the list. Watch the train go up the line and come back down.

<figure data-figure="first-minutes"></figure>

At minute `t`, the train is at the last stop that has already begun. That is the last box in the list that is at most `t`.

Every wait is at least one minute, so the list only grows. Test the middle box:

- If that stop begins at or before `t`, every stop before it does too. The answer is this stop or a later one.
- If it begins after `t`, so does every stop past it. The answer is an earlier stop.

Either way, about half of the boxes are ruled out. Doing this until one box is left is called binary search.

<figure data-figure="search"></figure>

### Why it's correct

Stop `lo` always begins at or before `t`, and every stop after `hi` begins later. Each look keeps both true and brings `lo` and `hi` closer. When they meet, stop `lo` has begun and the next one hasn't, so the train is at stop `lo`.

The list has one extra box at the end, the minute the next loop begins. It is never chosen, because `t` is always less than `loop`.

### The trap: a stop's first minute

A nearby version finds the first box at or after `t`, then steps back one. That works inside a stop. On the first minute of a stop, the box it finds is already the right one, so stepping back is wrong. The picture below runs it on another line, with waits 3, 1, 2 and 2.

<figure data-figure="off-by-one-stop"></figure>

To step back safely, look for the first box greater than `t`. A box equal to `t` must not count.

### Cost

Building the list takes O(n) time. Each query takes O(log n), at most 18 looks for the 200,000 stops of the longest line. The total is O(n + q log n) time. The list of first minutes takes O(n) space.
