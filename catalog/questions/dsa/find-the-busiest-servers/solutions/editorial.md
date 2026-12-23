## Check servers one by one

The rule is easy to follow by hand. The hard part is that a request may have to pass many busy servers before it finds a free one.

Start by doing exactly what the rule says. For each server, keep the time it is free again. For request `i`, look at server `i % k`, then the next, wrapping past the end. The first server free by the arrival time takes the request. If all `k` are busy, the request is dropped.

The picture below runs this on the fourth example. Each row is a server, and a filled box means it is busy. Watch the crosses: each one is a busy server we looked at and could not use.

<figure data-figure="walk"></figure>

The answer is right, because we follow the rule word for word. But when most servers are busy, every request walks past most of them. That is O(n × k) time for `n` requests. With 100,000 requests and 50,000 busy servers, it is billions of looks. The space is O(k).

## Free-server counter and a heap of finish times

Look down one column of the timetable. The walk only wants the first empty box at or after its first choice. Everything it looks at before that is wasted.

Counting removes the walk. Suppose 1 free server is numbered below the first choice. Skip that one, and free server number 2 is the first one at or after the choice. If no free server lies ahead, wrap round and take free server number 1.

The picture below runs the same example. The arrow sits at the first choice, and the sentence counts the free servers above it. Watch the count lead straight to the server the walk found.

<figure data-figure="count"></figure>

### Keeping the free servers up to date

Before placing a request, we must free every server that has finished. A min-heap keeps its smallest item in front. Store each busy server with its finish time, and the next to finish is always there. Take servers off while the front time is at most the arrival time.

"At most" matters. In the example, servers 0 and 3 finish at exactly 6, when request 5 arrives, and that request needs one of them. On `release-on-arrival`, treating such a server as busy gives the wrong answer.

### Counting without a scan

We now ask two things about the free servers: how many are below a number, and which one is number `r` in order. Checking every server would bring the slow walk back.

A Fenwick tree, also called a binary indexed tree, answers both. It is a list where each entry holds the free count of one block of servers. Block sizes are powers of two. Any "how many below" adds up at most about log k blocks.

Finding free server number `r` uses the same blocks, largest first. If a block has fewer than `r` free servers, skip it whole and take its count off `r`. Otherwise try a smaller block. When a server becomes busy or free, only the few blocks that hold it change.

### Why it is correct

Arrivals only move forward in time, so a server taken off the heap has truly finished. The ones left are truly busy. So the count is exact, and it picks the same server as the walk.

One trap is left. A dropped request still uses up its turn, because the first choice comes from the request number, not from how many were handled. On `dropped-keeps-turn`, two servers get `arrival = [1, 2, 3, 4]` and `load = [3, 2, 1, 1]`. Request 2 is dropped, and request 3 still goes to server 1 first. Counting only handled requests sends it to server 0, which returns `[0]` and not `[1]`.

### Cost

Each request goes onto the heap at most once and comes off at most once. It also takes a few steps on the Fenwick tree. All of these are O(log k), so the requests take O(n log k) time. Setting up the servers and reading the counts adds O(k). The tree, the heap and the counts each hold at most about `k` items, so the space is O(k).
