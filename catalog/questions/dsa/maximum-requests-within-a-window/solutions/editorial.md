## Try every request as the start

A window can start at any moment, up to a billion of them. Trying each one is hopeless, so we first need fewer places to start.

Take a window that starts on empty time. Move it right until it starts at the first request it covers. The start passes over empty time only, so no request is lost. The far end moves on, so it may even gain one.

<figure data-figure="snap"></figure>

So some best window starts at a request. That leaves only `n` starts. For each one, look at every request and count those from `start` to `start + window`.

The picture below does this on the first example. The grid has a row for each start and a column for each request. Each step fills a whole row, blue where the window covers the request.

<figure data-figure="every-start"></figure>

It is correct, but five requests took 25 looks. With 100,000 requests that is 10 billion. The time is O(n²) and the space is O(1).

## Sort, then slide two ends

The rows repeat work, because the times are in no order. Finding that 5 is too far from 1 tells us nothing about the next request in the list.

Sort the times, and it does. If a window from 1 can't reach 5, it can't reach anything after 5 either. So once a start is too early for one request, it is finished for good.

Now one window is enough. `right` takes each request in turn. `left` is the window's start. While `times[right] - times[left]` is more than `window`, move `left` forward. Then the window holds every request from `left` to `right`, which is `right - left + 1` of them.

Watch what happens when 5 arrives, and then 9. Each start that is too early is crossed out, with the rest of its row.

<figure data-figure="slide"></figure>

Nine looks were enough here, not 25. A window that grows at one end and shrinks at the other is called a sliding window. The two ends are two pointers, and both only move forward.

### Why nothing is missed

A start is dropped only when the newest request is too far from it. Every later request is at least as far, so no later window can use that start.

We stop dropping at the first start that fits. So for each `right` we count the largest window that ends there. The best window ends at some request, so we count it too.

### The traps

**Forgetting to sort.** The check compares the newest request with the first one in the window. That only works if the first is the earliest. The picture below runs the same code on an unsorted list. It returns 4, and the answer is 3.

<figure data-figure="not-sorted"></figure>

**Leaving out the far end.** Both ends of the window count, so requests exactly `window` apart fit together. The loop must drop a start on `>`, not on `>=`. On `[0, 5, 10, 15]` with `window = 5`, the answer is 2, but `>=` gives 1.

**Cutting time into fixed blocks.** Counting requests in 0 to 3, 4 to 7 and so on misses a window that crosses from one block to the next. In the first example no block holds more than 2, but the window from 1 to 4 holds 3.

### Cost

Sorting takes O(n log n) time. After that, `right` moves `n` times and `left` moves at most `n - 1` times, so the walk is O(n). The total is O(n log n). The sorted copy takes O(n) space.
