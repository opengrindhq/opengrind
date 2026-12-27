## Count the windows for each request

Each request has three counts to check, and each count looks back over a different stretch of time. The simplest way is to look back at everything.

For each request, read every request up to it, once for each limit. A time counts when it is later than `t - w`, where `w` is the window's length in seconds. If any count is over its limit, drop the request.

The picture below runs this on the fourth example. Each step is one request and fills one row. The colours follow the 10-second limit: green times count, and orange ones were read and are too old.

<figure data-figure="read-everything"></figure>

It is correct, because every request that could count is read. But 100,000 requests make about 5 billion reads for each limit. That is O(n²) time, and O(1) space.

Most of that work repeats the row above. Look down the grid at the green cells. They always form one unbroken run that ends at the current request. The left edge of that run moves right or stays put.

## Three moving starts

The times are sorted, so once a time is too old for one request, it is too old for every later one. Each window therefore needs only its start: the position of the first request still inside it.

When a request arrives at position `i`, move the start past the times that are now too old. Everything from the start to `i` counts, so the count is `i - start + 1`. No request is read again to get it.

The three windows have different lengths, so they need three starts. The picture below draws the list once for each limit. Watch the orange part of each row: it only grows, and it grows sooner in the shorter windows.

<figure data-figure="moving-starts"></figure>

At time 13, the 10-second window covers times 4 to 13. The request at 3 is exactly 10 seconds old, so it leaves. The fourth request at 13 is dropped, but it stays in the windows. The request at 63 still counts it.

A stretch of a list whose two ends only move forward is called a sliding window. Here there are three, sharing one right end.

### Why the counts are right

A start stops at the first time later than `t - w`. Everything before it is too old, and sorting puts everything after it inside the window. So the positions between the start and `i` are exactly the requests to count, dropped ones included.

### Forgetting the dropped requests

A tempting version keeps a list of the accepted requests and counts only those. The picture below runs it on four requests in every second from 0 to 6. Compare the two rows of counts.

<figure data-figure="forgotten"></figure>

By second 5 more than 20 requests have really arrived, so every request from then on should be dropped. The wrong count is still under the limit, and five requests get through. It returns 8, and the answer is 13.

### Cost

Each start moves forward at most `n` times over the whole run, not for each request. With three starts, that is O(n) time. We keep three starts, three counts and the number dropped, so it is O(1) space.
