## Try every start

It is easy to check one piece. The hard part is choosing where to close it.

Closing as soon as a piece is allowed goes wrong. The picture below does that on the first example.

<figure data-figure="too-early"></figure>

Making each piece as long as possible goes wrong too. The first five characters, `00110`, are an allowed piece. But they leave `10`, which alternates.

So we can't pick a piece by looking at it alone. We need to know how well the rest can be cut. Let `best[i]` be the fewest pieces that cover the first `i` characters. The last of those pieces ends on character `i - 1`, and starts somewhere before it. If it starts at `start`:

`best[i] = best[start] + 1`

Try every allowed start and keep the smallest result. Building each answer from saved earlier ones is called dynamic programming.

Which starts are allowed? The piece must fit in the frame, so the start can't be too far back. It must also hold an equal pair, so the start can't come after the first character of the last equal pair.

In the picture below, each step fixes one last character and tries its starts. In the lower grid, watch the block of allowed starts, blue and green.

<figure data-figure="starts"></figure>

It is correct, because each step tries every start the last piece could have. But 100,000 characters with a frame just as large make about 5 billion tries. That is O(n × frame) time and O(n) space.

## Keep the useful starts in a deque

**The allowed starts are always one unbroken block, and both its ends only move right.** As the last character moves on, so does the earliest start that fits in the frame. A new equal pair lets later starts in. A start that has left never comes back.

So keep the block, and find its smallest `best` without reading it all. Say start 1 and start 2 are both allowed, and start 2 needs no more pieces than start 1. Start 2 also stays in reach longer. Nothing will ever need start 1 again, so drop it.

Do this each time a start joins at the back. The ones left need more and more pieces from front to back, so the front is always the best. Before reading it, let the front go if it is too far back.

A list open at both ends is a deque. One kept in order like this is a monotonic deque, and reading the smallest value of a moving block with it is a sliding window minimum.

The picture below runs this on the first example. Watch start 2: it waits behind start 0, then takes over when start 0 is too far back.

<figure data-figure="front"></figure>

### Why nothing is missed

A start leaves for one of two reasons. It is out of reach for good, or a later start needs no more pieces. Neither kind is needed again.

A start must not join too early. On `s = "10"` with `frame = 2`, letting start 0 in with no equal pair returns 1. The only piece alternates, so the answer is -1.

The front must go on time too. On `s = "0000"` with `frame = 3`, never letting start 0 go returns 1. That piece is 4 long, and the answer is 2.

If no start is allowed, `best[i]` stays infinite. If the last one is infinite, return -1.

### Cost

One step may add or drop many starts. But each start joins once and leaves at most once, so all of that together is O(n) time, however large the frame is. The `best` list and the deque take O(n) space.
