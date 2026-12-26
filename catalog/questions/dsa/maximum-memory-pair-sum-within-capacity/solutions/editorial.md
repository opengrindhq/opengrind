## Check every choice

A choice can be one download, one game, or one of each. We don't know the best total in advance, and we also need to count every choice that reaches it.

The simplest way is to try them all. Look at every item alone, then add every download to every game. Keep the largest total that fits. Then go over the choices again and count the ones that reach it.

The picture below runs this on the first example. The grid has a cell for every choice, with one more row and column for an item alone. Watch how each total settles only its own cell.

<figure data-figure="every-choice"></figure>

It is correct, because no choice is skipped. But with `n` downloads and `m` games there are `n × m` pairs. At the limits that is 10 billion, which is too slow. The time is O(n × m) and the space is O(1).

## Sort, then sweep once

For one download, only one game size matters: the largest that still fits. A smaller game gives a smaller total, and a larger one doesn't fit.

Now take the downloads from smallest to largest. A game too big for this download is too big for every later one. So we can drop it for good.

That gives the sweep. Sort both lists, and put a pointer `j` on the largest game. For each download, move `j` down while the total is over `capacity`. The game it stops on is the largest that fits. Each move drops one game, so `j` crosses the list only once. Walking two sorted lists like this is called two pointers.

The best starts from the items alone, so they are never forgotten. The picture below sweeps the first example. Watch the smaller games get crossed out without being added.

<figure data-figure="sweep"></figure>

### Count the choices

Once we know the best total, a download needs a game of exactly `best - download`. A table of game sizes says how many games have that size. Such a table is called a hash map. Then add one for each item that equals the best alone.

The picture below shows the whole method on the second example, where one dropped game saves work and two choices tie.

<figure data-figure="drop-and-count"></figure>

### Why nothing is missed

Every pair is either added, over the capacity, or no larger than a pair that was added and fits. So the sweep finds the best total. The count then looks at every download with every game size, dropped or not.

When nothing fits, the best stays 0. Every size is at least 1, so no choice reaches 0 and the answer is 0.

### Two ways to go wrong

**Trying pairs only.** The picture below does this on `single-beats-pairs`. It returns 0, but one game alone fills the capacity.

<figure data-figure="pairs-only"></figure>

**Counting each size once.** On `duplicate-pairs-trap`, two downloads of 3 each go with a game of 4. That is two choices, but sets of sizes find only one.

### Cost

Sorting takes O(n log n + m log m) time. The sweep and the count take O(n + m), so sorting is the larger part. The sorted copies and the table take O(n + m) space.

The answer can reach 10 billion, so C++ and Java need a 64-bit count.
