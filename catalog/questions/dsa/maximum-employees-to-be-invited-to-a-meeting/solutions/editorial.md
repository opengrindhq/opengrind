## Follow the favorites from every member

Trying every group in every order is hopeless, even for 20 members. But the favorites leave very little choice.

Draw an arrow from each member to their favorite. A seated member needs their favorite seated, who needs their own favorite seated, and so on. The members run out, so the arrows must come back round. Every seating is built on a ring of arrows, and rings come in two sorts.

**A ring of three or more.** Each member has one neighbour they like and one who likes them. Both their seats are taken, so nobody else fits. The ring fills a table alone.

**A pair who like each other.** Each of them has one free side. A fan can sit there, then a fan of that fan, and so on: a line. Only one line fits on each side, so take the longest.

A pair with its lines is a chain with two loose ends. Everyone in it already sits beside their favorite, so chains can sit one after another. That is why pairs add up and rings don't.

<figure data-figure="one-table"></figure>

So we need each ring's size, and the longest line that ends at each member of a pair. The simplest way is to walk along the arrows from every member. A walk that returns to its start has measured a ring. A walk that ends at a pair has measured a line.

The picture below walks the third example. Watch member 7: the walk passes 6 and 4, which had walks of their own already.

<figure data-figure="walks"></figure>

It is correct, because every ring and every line gets a walk. The cost is the repeated steps. If 100,000 members form one long line, the walks take about 5 billion steps. That is O(n²) time and O(n) space.

## Peel off the members nobody likes, then read the rings

One long line was walked again from each of its members. We want to measure it once and pass the length along.

Start with the members nobody likes. No fan can make their line longer, so its length is final. Remove one, and tell their favorite: "the line behind you is mine plus 1". The favorite keeps the longest such number. Once their last fan is removed, their own line is final too, and they are next.

The picture below runs this on the fourth example. Watch member 3, who hears first from 10 and then from 8.

<figure data-figure="remove"></figure>

The members of a ring are never removed, because each one keeps a fan inside the ring. So whoever is left is on a ring. This way of removing nodes with no arrows into them is called topological sorting.

Now walk round each ring once. A ring of three or more competes for the best ring. A pair adds 2 plus the line behind each of its members.

<figure data-figure="read-rings"></figure>

The answer is the larger score, because a big ring and the pairs can't share a table.

### Why nothing is missed

Any seating is either one big ring or a set of chains. The first score is the best of the big rings. The second takes every pair, with the longest line on both sides, and no line can serve two pairs.

Two slips are easy to make. Keeping only the best pair gives 3 on `pairs-beat-ring`, but its three pairs seat 7. Adding up all the fans behind a member, not just the longest line, gives 7 on `star-into-pair`. Only 4 can sit.

### Cost

Each member is removed once or read once on a ring, so the time is O(n). The counts, the lines and the queue each hold at most one entry for each member, so the space is O(n).
