## Recount the recent bids every time

A user can stop qualifying without doing anything. Their old bids stop counting while somebody else is bidding. So the smallest qualifying ID can change even when that user is silent.

The simplest answer trusts nothing from before. For each new bid, walk back over the earlier bids until one is `w` or more seconds old. Count the bids of each user on the way. Then take the smallest user with at least `k`.

The picture below runs this on the fourth example. The shaded stretch is what each bid reads again.

<figure data-figure="recount"></figure>

It is correct, because times never decrease. Once one bid is too old, every bid before it is too old as well.

But neighbouring bids read almost the same stretch. If all 200,000 bids fit in one window, that is about 20 billion reads. So this takes O(n²) time in the worst case, and O(n) space for the counts.

## Per-user windows with a candidate heap

Counting for one user is easy to keep up to date. Give each user a queue of their bid times, oldest first. A new time goes in at the back. Times that are too old leave from the front.

The hard part is the smallest qualifying ID. A first idea is a list of qualifying users: add a user when they reach `k` bids, and read the smallest. The picture below shows it going wrong on the test `stale-qualifier-trap`.

<figure data-figure="never-removed"></figure>

User 1 should have left the list, but no bid of theirs came to trigger it. Checking every listed user at every bid would fix that, and would be slow again.

Joining and leaving are different. **A user can start qualifying only at their own bid, but can stop at any moment.** So we always see a user join. We don't have to see them leave, as long as we check before we use their ID.

And only one ID is ever used: the smallest. A min-heap keeps its smallest item in front, and adds an item or removes the front one in O(log n) time. So put a user into the heap whenever their own bid leaves them qualifying. Before reading the front, drop that user's old times and count what is left. If it is fewer than `k`, pop them and look at the next front.

The picture below shows every one of those looks on the fourth example. Watch what happens to user 2.

<figure data-figure="front-check"></figure>

Leaving an outdated entry in place until it reaches the front is called lazy deletion.

Here is the whole stream, one bid at a time, with the row each bid returns.

<figure data-figure="whole-stream"></figure>

### Why it's correct

Every user who qualifies now is in the heap. Their latest bid put them there, because the bids that count now already counted then. We pop a user only when they don't qualify, and they can qualify again only through a new bid, which puts them back.

So when the front user qualifies, they are the answer. Every other qualifying user is also in the heap, and none has a smaller ID.

One comparison is easy to get wrong. A bid exactly `w` seconds old no longer counts, so a time goes when it is at or before `t - w`. Keeping it breaks the test `exact-window-edge`.

### Cost

A user may be in the heap several times, once for each bid that left them qualifying. That is at most one entry per bid, and an entry popped is gone for good. So there are at most `n` pushes and `n` pops, at O(log n) each.

Each time enters and leaves its queue once. The total is O(n log n) time. The queues and the heap hold at most one entry per bid, so space is O(n).
