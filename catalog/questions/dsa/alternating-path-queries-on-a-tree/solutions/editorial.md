## Walk the path for every question

Checking one path is easy once you have its heights in order. Finding that order, again and again while heights change, is the hard part.

Pick city 0 as the top of the tree, so every other city has one parent. To list the path between two cities, climb from both ends, always from the deeper one, until they meet.

Then walk the list. Each step must be up or down, never flat, and must go the other way from the step before. The picture below does this for two questions on a small tree.

<figure data-figure="walk"></figure>

It is correct, because it checks the rule word for word. But a path can hold all `n` cities, so each question costs O(n) time. With 100,000 cities in a row, 20,000 questions can take over 600 million steps. The space is O(n).

## Path summaries on heavy chains

Most of a path hasn't changed since the last question. If a stretch is known to alternate, we shouldn't walk it again. So what must we know about a stretch to join it to the next one?

<figure data-figure="join"></figure>

Only the step between the two stretches is new. So a stretch keeps whether it alternates and four facts: its first and last heights, and the directions of its first and last steps. Joining two stretches takes constant time. A stretch of one city has no steps, so its directions are 0.

### Cut the tree into chains

Ready-made stretches need a line, and a tree isn't one. So we cut it into chains. From each city, the chain goes on to the child with the most cities in its part of the tree. Any other child starts a chain of its own.

<figure data-figure="chains"></figure>

Climbing out of a chain at least doubles the number of cities below you. That can happen at most 16 times with 100,000 cities, so a path crosses few chains. This is heavy-light decomposition.

### Keep the stretches in a tree of boxes

On the line, a part of a chain is a range of positions. Keep these facts for the whole line, its halves, their halves, and so on down to single positions. This is a segment tree. Any range is made of O(log n) of its boxes.

A box may cover cities that no road joins. Its facts mean nothing by themselves, but we only ever read ranges inside one chain.

When a height changes, only the boxes over that position are worked out again.

<figure data-figure="change"></figure>

### Answer a path

Take the end whose chain starts deeper, read the chain from that city up to its start, and climb to the parent. Repeat until both ends are on one chain, then read the range between them.

Positions grow downwards, but the left end of the path climbs. So its stretches are read backwards: swap the two heights, and swap and reverse the two directions.

<figure data-figure="ask"></figure>

### Why it's correct

The stretches cover every city of the path once, in path order. Every step is either inside a stretch or between two neighbours, so each is checked exactly once. Each pair of steps in a row is compared inside a stretch or at a join.

Checking each stretch alone isn't enough. In the last picture all three stretches alternate, yet the answer is false. The fault lies between two of them.

Another trap is to compare the depths of the two cities, not of their chains' starts. On a path from city 3 to city 1 of the first picture's tree, that climbs past the city where the two ends meet.

### Cost

Building takes O(n) time. A height change takes O(log n). A question reads O(log n) chains, each from O(log n) boxes, so it takes O(log² n). The space is O(n).
