## Check each building from the left

Alice and Bob may need several moves each, and there are many ways to go. But the route never matters. If building `j` is to your right and taller than yours, one move takes you there.

So testing a building `j` is quick. Each person must already stand in `j`, or start left of it in a shorter building. Try the buildings from the left, and stop at the first one that works for both.

The picture below runs this on the fourth example. Watch how much of the grid turns blue: those tries found nothing.

<figure data-figure="walk-the-street"></figure>

It is correct, because it tries every building in order. But one query may try them all. With 50,000 buildings and 50,000 queries, that is up to 2.5 billion tries. The time is O(n × q), and the extra space is O(1).

## Sweep from the right with a stack of taller buildings

First, simplify the question. Call the left building of the pair `a` and the right one `b`. Swapping Alice and Bob changes nothing.

- If `a` and `b` are the same building, they have already met there.
- If `a` is shorter than `b`, one move goes from `a` to `b`. The answer is `b`.
- Otherwise `a` is at least as tall as `b`. They must meet right of `b`, in a building taller than `a`. Such a building is taller than `b` too.

So each open query asks one thing: which is the first building right of `b` that rises above a bar, the height of `a`? The picture below sorts the five queries this way.

<figure data-figure="one-bar"></figure>

### Drop the hidden buildings

Take two buildings, where the left one is at least as tall. Any bar the right one clears, the left one clears too, and it comes first. So the right one can never be the answer for a query that waits further left. It is hidden.

Walk from the right and drop buildings as they become hidden. Those that are left form a stack. The nearest building is on top, and heights grow towards the bottom. This is called a monotonic stack.

<figure data-figure="hide"></figure>

### Search the stack

When the walk reaches `b`, answer its waiting queries before `b` itself goes on the stack. The stack then holds exactly the useful buildings right of `b`.

Heights only grow down the stack. So the buildings that are too short are all at the top, and the tall enough ones are all below them. The answer is the first tall enough one. A binary search finds that split: look at the middle entry, and drop the half that can't hold it.

The picture below stops at the three waiting queries, with the stack as it is at that moment.

<figure data-figure="answer"></figure>

### Why nothing is missed

A building leaves the stack only when a nearer one, at least as tall, takes its place. So the first building above the bar is never dropped before its query is answered.

"First" matters. The tallest building, at the bottom, may clear the bar too, but it can be further right than needed. In the fourth example, query `[4, 3]` would then get 6 instead of 5.

Equal heights matter too. On `heights = [4, 4, 4, 4]`, nobody can move, so different starts never meet. Treating an equal `b` as reachable returns 3 for query `[0, 3]`, but the answer is -1.

### Cost

Each building goes on the stack once and comes off at most once, so the walk is O(n). Each query needs at most one binary search, which is O(log n). That is O(n + q log n) time in all. The stack and the waiting queries take O(n + q) space.
