## Ask every user

Three calls change the same facts, and each one looks at them from a different side. A join needs a free ID. A leave needs everything one user owns. A request needs everyone who owns one chunk.

Start with the least we can store: for each current user, the set of chunks they own. A leave deletes that user's set. A join tries 1, 2, 3 and so on until an ID is free.

A request has a harder time. Nothing says who owns a chunk, so it has to ask every user. The picture below runs the fourth example, one call per step. Watch how many users each request asks, even when the answer is nobody.

<figure data-figure="ask-everyone"></figure>

Say `u` users are present. A request looks into `u` sets, and a join may try `u` IDs. With 5,000 users and 5,000 requests, that is 25 million looks, most of them for nothing. The sort adds O(k log k) for the `k` owners found. The space is one entry for each chunk a user owns.

## Free-ID min-heap with owner sets

Two questions are slow here: which ID is the smallest free one, and who owns this chunk. Each gets its own fix.

### The smallest free ID

A free ID is one of two kinds. It was never given out, or it was freed by someone who left.

IDs are first given out in order: 1, 2, 3. So one counter, `next_id`, describes all the new ones. Freed IDs come back in any order, and we only ever want the smallest. A min-heap does that job: it keeps its smallest item in front, and adds or removes one in O(log n).

**Every freed ID was given out once, so it is below `next_id`.** That is why a join takes from the heap first, and uses the counter only when the heap is empty.

In the picture below, users 2, 1 and 3 leave in that order. Watch which ID is in front of the heap, and what `next_id` does while the heap has something in it.

<figure data-figure="smallest-free"></figure>

Reusing the ID freed last looks just as good. On `freed-out-of-order` it hands out 3 when 1 is free.

### Who owns this chunk

Asking everyone is slow because ownership is stored by user only. So store it by chunk as well: `owners` keeps, for each chunk, the set of users who own it. A request reads that one set and sorts it.

Why keep `owned` too? For the leave. It says which chunks a user has, so a leave cleans those chunk sets and opens no others.

The picture below runs the fourth example again. Watch how few rows each call touches.

<figure data-figure="both-ways"></figure>

### Why it's correct

Both sides hold the same facts, because every call that changes one side changes the other. So a chunk's set is always exactly its current owners.

Leaving out one half of a change breaks that. Suppose a leave frees the ID but forgets the chunk sets. On `old-id-new-user`, a newcomer gets the old ID and seems to own a chunk they never had.

<figure data-figure="old-owner-trap"></figure>

The order inside a request matters too. Build the list first, then add the user who asks. Otherwise `basic-join-request` returns `[1, 2]` where the answer is `[1]`.

### Cost

A join or a leave does one heap step, and one set step for each of the user's `c` chunks: O(c + log u). A request sorts the chunk's `k` owners: O(k log k). Users who don't own the chunk cost nothing. Each ownership is stored twice, and each freed ID once, so the space is O(ownerships + u). Here `u` is the most users present at once.
