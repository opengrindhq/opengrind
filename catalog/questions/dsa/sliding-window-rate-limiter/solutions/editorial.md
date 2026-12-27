## Recount for every request

Each request asks about a different stretch of time. A count that was right at second 5 can be wrong at second 6, because old requests stop counting as new ones arrive.

The simplest way is to look back every time. For each request, read every request so far. Count the ones by the same user that are later than `now - window`, and check whether that user was ever refused.

The picture below walks the fourth example, with a limit of 2 and a window of 5 seconds. Watch the bottom row, which shows every request the step has to read.

<figure data-figure="recount"></figure>

It is correct, because nothing in the past is skipped. But the row grows by one at each step. With 100,000 requests, that is about 5 billion reads. This is O(n²) time and O(1) extra space, which is too slow.

Most of those reads are wasted. They look at other users, at times that are far too old, and at users we already know are refused.

## Per-user recent times

Time never goes back, so the start of the window never moves back either. Once a request is too old for its user, it is too old for every later request too. We can throw it away.

So give each user their own list of times that still count. A new time is always the latest, so it joins the back. The oldest is always at the front, so the old ones leave from there. A list used from both ends like this is a deque, or double-ended queue.

For each request, do four things:

1. If the user was refused before, refuse at once.
2. Drop times from the front while they are at `now - window` or before.
3. Add `now` at the back.
4. If more than `limit` times are left, refuse, and remember the user as refused.

The picture below runs this on the same example. Watch the orange part of each user's row. It only grows, and the kept times under it stay few.

<figure data-figure="keep-recent"></figure>

This is the sliding window pattern, with one window per user.

### Why nothing is miscounted

The front is the oldest time kept. When it is still inside the window, so is everything behind it, and we can stop dropping. What is left is exactly what the recount would find, so its length is the count.

Two details decide the answers. A request exactly `window` seconds old has left. In the example, user 1's request at 0 is gone by second 5. Keeping it would refuse the request at 5. The test `window-edge-exact` catches this mistake.

And a refusal is for good. At second 11, user 1's window holds one request, but the answer is still `False`. The test `sticky-trap` fails without the set of refused users.

It is tempting to cut time into fixed blocks and count per block. With a limit of 2 and a window of 10, requests at 8, 9 and 10 fall in two blocks, so all three get through. They are within 10 seconds of each other, so the third must be refused. That is the test `fixed-window-trap`.

### Cost

Each time joins a list once and leaves it at most once. So the dropping adds up to at most `n` steps over the whole run, even if one request drops many. That is O(n) time on average, with a hash map for the lists and a hash set for the refused users.

The lists hold at most every request, so it is O(n) space.
