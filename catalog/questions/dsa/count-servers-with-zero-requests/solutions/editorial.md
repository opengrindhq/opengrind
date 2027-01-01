## Scan every request for every query

A server is idle when nothing happened to it, and `logs` only tells us what did happen. So count the busy servers instead, and subtract them from `n`.

The direct way is to take one query at a time. Work out its window, `q - x` to `q`, and read the whole log. Put the server of each request inside the window into a set. A set keeps one copy of each server, so a server with three requests still counts once. The answer is `n` minus the size of the set.

The picture below runs this on the fourth example. Watch the grid on the side: it has a cell for each request read, and every query fills a whole row.

<figure data-figure="every-request"></figure>

This is correct, but it reads every request for every query: O(logs × queries) time. With 100,000 of each, that is 10 billion reads. The set holds at most one entry for each busy server, so the extra space is O(min(n, logs)).

Most of that reading is repeated. Windows of nearby queries overlap, and each query still starts from nothing.

## Sweep the sorted requests and queries together

Answer the queries in time order instead. Every window has the same length, so when `q` grows, both ends of the window move right. A request that has left the window can never come back.

So sort the requests by time, and sort the queries by time too. Keep one window and move it from query to query. At each query:

1. Add the requests that have arrived, those with a time of at most `q`.
2. Remove the requests that are now too old, those with a time below `q - x`.

Two positions in the sorted requests are enough for this: `added` and `removed`. Everything between them is inside the window. This is a sliding window, moved by two pointers.

We also need the number of busy servers without counting them again. Keep `hits`, the number of requests each server has inside the window. When a count goes from 0 to 1, the server becomes busy, so `active` goes up by one. When a count drops back to 0, `active` goes down by one. The answer is `n - active`.

The picture below runs this on the same example. Watch the counts at the second step: server 1 loses a request and stays busy.

<figure data-figure="moving-window"></figure>

The queries were sorted, but the answers must come back in the order given. So we sort the positions of the queries, not the queries alone, and write each answer at its own position.

### Why the counts are needed

It is tempting to keep only a set of busy servers, and drop a server when one of its requests leaves. But another request of that server may still be inside. The picture below makes this mistake on the same example.

<figure data-figure="dropped-early"></figure>

### Why it is correct

After the two loops for a query, the requests between `removed` and `added` are exactly those with a time from `q - x` to `q`. So `hits` is right for every server, and `active` counts the servers above 0.

Adding comes before removing. A request can arrive and get too old between two queries, as the one at time 12 does in the picture. Remove first, and that request is added after the removals and wrongly counted.

### Cost

Sorting takes O(logs × log logs + queries × log queries) time. After that, each request is added at most once and removed at most once, so the pass is O(logs + queries). The counts, the sorted requests and the query order take O(n + logs + queries) space.
