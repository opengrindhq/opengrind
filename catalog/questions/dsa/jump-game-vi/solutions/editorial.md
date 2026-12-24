## Scan the reach

You want to jump over the negative numbers, but a jump is at most `k` places. Sometimes you must land on one, and the least bad number now can lead somewhere worse.

Taking the biggest number in reach fails. On `nums = [7, -2, -7]` with `k = 2`, it lands on the -2 and then the -7, for a score of -2. Jumping straight to the end scores 0.

So ask a smaller question at each position: what is the largest score of a walk that lands exactly here? Call it the best score of that position.

The last jump of such a walk came from one of the positions up to `k` back. The walk up to there should be the best one too. So for position `i` after the first:

`best[i] = nums[i] + largest best[j] in reach`

Building each answer from saved earlier ones like this is called dynamic programming. The picture below fills in the best scores of the fourth example. The arrow is the jump each position chose, and the grid keeps every choice in green.

<figure data-figure="scan"></figure>

The walk must end on the last position, so the answer is the last best score. Here that is 1, even though 6 appears earlier. The jumps lead back from position 6 to 3, then to 1, then to 0.

It is correct, because each step tries every position the jump could start from. But 100,000 numbers with `k` just as large take about 5 billion reads. That is O(n × k) time and O(n) space. The addition is quick. Finding the largest score in reach is the slow part.

## Keep the best candidates in a deque

**Once a newer position has a score at least as large, nobody needs to jump from the older one again.** The older one goes out of reach first. So any later position it can reach, the newer one can reach too.

So drop those older scores the moment they are beaten. The ones left go down in value, from oldest to newest. The front is always the largest, and the one to jump from.

We add and drop at the back, and let the front go when it is out of reach. A list open at both ends is a deque. One kept in falling order like this is called a monotonic deque.

The picture below fills in the same best scores. Watch the 4: it waits behind the 6, then takes over when the 6 is too far back.

<figure data-figure="deque"></figure>

### Why nothing is missed

A position leaves the deque for one of two reasons. It is out of reach for good, or a newer position scores at least as much. Neither kind is needed again, so the largest score in reach is always at the front.

The front must go at the right moment. On `nums = [10, -1, -1, -1, -1, -1]` with `k = 2`, never letting it go jumps straight from the 10 to the end. That returns 9, but the answer is 7.

It must not go too early either. A jump of exactly `k` is allowed, and the fourth example ends with one.

### Cost

One step may drop many positions. But each position goes in once and comes out at most once, so all the drops together are at most `n`. That is O(n) time, however large `k` is. The best scores take O(n) space.
