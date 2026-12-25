## Try every next pair, backing up when stuck

Each pair tells you which number must come next. It doesn't tell you which pair to pick when several start at that number, or which pair goes first.

So try them all. Any pair may go first. After that, add an unused pair that starts where the line ends. When none fits and pairs are left over, undo the last pair and try another.

The picture below runs this on the second example. Watch how far a line gets before it fails.

<figure data-figure="every-line"></figure>

It finds a valid line, because every possible order is covered. But each choice can branch again, so there may be up to `n!` orders for `n` pairs. The time is O(n!) in the worst case. The line and the marks for used pairs take O(n) space.

The tree shows two problems to solve. The first two pairs tried could never start a line, and the pair `2 → 9` kept running into a dead end.

## Walk until stuck, then splice in the loops

### Find where the line starts

Draw each pair as an arrow. A line that passes through a number uses one arrow in and one arrow out. Only the two ends of the line can be uneven.

So count the arrows leaving each number, minus the arrows arriving.

<figure data-figure="find-start"></figure>

If a number ends at 1, the line must start there. If every count is 0, the line ends where it began, so any number in the pairs can be the start.

### A dead end is the end of the line

Walk from the start along unused arrows. You can leave every number you enter, except one: the end of the line. So the first time you get stuck, you know which number is last.

Write that number in the last place, then step back along the walk. A number with no unused arrow left is written in the next place to the left. A number that still has one starts a loop. The loop comes back to that number, so it fits into the line right there.

The picture below runs this on the same pairs. It takes `2 → 9` first, the choice that failed before. Watch the gap before 9 get filled by the loop.

<figure data-figure="from-the-end"></figure>

The code keeps the walk in a stack, a list where you add and remove at the same end. It appends each finished number to `route`, so `route` runs from the last number to the first. Reverse it, and each two neighbours are one pair.

A walk that uses every arrow of a graph once is called an Eulerian path. This way of finding one is Hierholzer's algorithm.

### Why it is correct

A number is written just before the one its last arrow led to, or just before the place its loop left from. So every two neighbours in the line are a real pair.

No pair is left out. A number is written only when it has no unused arrow. A valid line exists, so all the pairs hang together, and the walk reaches every one of them.

Two near-misses break this:

- Stopping at the first dead end leaves pairs out. On `dead-end-trap`, going from 1 to 4 first strands three pairs.
- Always starting at the first pair fails on `start-in-middle`. The first pair starts at 2, but the line has to start at 1.

### Cost

Each pair is walked once, and each place in the line is written once. That is O(n) time for `n` pairs. The lists of arrows, the counts, the stack and the route take O(n) space.
