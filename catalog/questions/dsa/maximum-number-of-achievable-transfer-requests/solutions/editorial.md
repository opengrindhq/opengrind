## Try every set and count again

You can't judge a request alone. Moving someone from building 0 to building 1 is only fine if other granted requests make up for it.

So judge a whole set of requests at once. Give every building a balance: employees arriving minus employees leaving. A granted request takes 1 from the building it leaves and adds 1 to the building it enters. The set is allowed when every balance is zero.

Each request is granted or skipped, so `m` requests make 2^m sets. Work out the balances of each one, and keep the largest set that is allowed.

The picture below does this for the first example. Watch for the green row: two requests, and no red.

<figure data-figure="every-set"></figure>

It is correct, because no set is skipped. With at most 16 requests there are at most 65,536 sets.

### Cost

One set reads all `m` requests and then checks all `n` balances. That is O(2^m · (m + n)) time. The balances need O(n) space.

Most of that work is repeated. Two sets can differ by one request, yet we start again from zeros for each.

## Grant, undo and carry the balances

Granting a request changes only two balances, and undoing it changes the same two back. So don't start again. Carry the balances from one set to the next.

Decide the requests in order:

1. Grant the request: move its two balances by one. Then decide the requests after it.
2. Undo it: move the two balances back. Now skip it, and decide the requests after it again.
3. When every request is decided, check the balances.

Making a choice, exploring what follows and then undoing it is called backtracking.

Step 3 can be fast too. Keep a count of the buildings whose balance is not zero, and update it whenever a balance reaches zero or leaves it. The set is allowed when that count is zero, so no building has to be looked at.

In the picture below, compare the two rows of balances. The purple cells are the ones that changed since the last set.

<figure data-figure="grant-and-undo"></figure>

### Why nothing is missed

Every request is both granted and skipped at each point, so each set has exactly one end in the tree. Undoing restores the balances exactly, so each end sees the balances of its own set and nothing left over.

Three slips break this:

- **Stopping when a building is not at zero.** A later request can still repair it. In the second example, the first request leaves two buildings off zero, and the third one closes the loop. Stopping early returns 1 instead of 4.
- **Dropping requests that stay in one building.** Such a request changes no balance, but it still counts as granted. With two buildings and requests `[1, 1]` and `[0, 0]`, both are of this kind, so dropping them returns 0 instead of 2.
- **Forgetting to undo.** The moves of an old set stay in the balances of the next. On the first example that returns 0 instead of 2.

### Cost

The tree has fewer than 2^(m + 1) boxes and ends. Each one costs a few steps, however many buildings there are. That is O(2^m) time. The walk goes `m` requests deep and keeps `n` balances, so it needs O(m + n) space.
