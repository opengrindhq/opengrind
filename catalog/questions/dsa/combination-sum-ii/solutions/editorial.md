## Try every set, then remove repeats

The hard part is the copies. With two 1s in the list, a set can use either one, or both. Using one or the other gives the same set of values.

The simplest plan ignores that at first. Sort the candidates. Then build a set one pick at a time, and keep track of the amount still left to reach the target. Each pick must come later in the list than the last one, so no candidate is used twice.

When nothing is left, the set is an answer. When the next candidate is bigger than what is left, stop, go back and try another pick. Building a set, then undoing the last pick to try the next, is called backtracking.

The same values can be reached through different copies. So put every answer in a collection that keeps equal sets once. The picture below runs this on `[2, 1, 3, 1]` with target 4. Compare the branch under the first 1 with the branch under the second.

<figure data-figure="every-set"></figure>

Nothing is missed, because every pick is tried. But the whole branch under the second 1 was wasted. With 100 copies of 1 and a target of 30, there is one answer, and the search would build it a hopeless number of times.

Each of `n` candidates is in a set or out of it, so there can be 2^n sets. Copying one takes up to `n` steps. That is O(n · 2^n) time, and the collection can take as much space.

## Sort, then skip equal values at the same point

Two equal candidates cause trouble only when they compete for the same place in a set. So try each different value once in each place, and no repeat is ever built.

The list is sorted, so equal values are neighbours. A repeat is easy to spot: it equals the candidate just before it. Skip it, unless it is the first choice for this place.

The picture below runs this on the same example. Watch the second 1. It is taken under the first 1, and skipped at the top.

<figure data-figure="skip-repeats"></figure>

### Why nothing is lost

At the top, the first 1 can be followed by everything after it, the second 1 included. So its branch already holds every set the second 1 could start. Skipping the second 1 there loses nothing.

No set comes up twice either. Values are picked in sorted order, and each place tries a value once. So only one path leads to each set.

Stopping early is safe too. Once a candidate is bigger than what is left, every later one is at least as big.

### The skip that goes too far

The code tests `i > start`, not `i > 0`. When `i` equals `start`, the candidate is the first choice for this place. An equal value before it is already in the set, so taking both is something new.

The picture below leaves that test out. The two red boxes should have been built, and an answer is lost with them.

<figure data-figure="skip-too-much"></figure>

The test `pairs-trap` catches the same slip: `[1, 1, 3]` goes missing.

The other slip is to search again from `i` instead of `i + 1`. Then one candidate can be picked twice. On `[9, 2, 5]` with target 4, that returns `[2, 2]`, though the list holds only one 2.

### Cost

When every value is different, nothing is skipped, and there can still be up to 2^n sets of picks. Copying an answer takes up to `n` steps. So the worst case is O(n · 2^n) time. In practice the target is small, so most branches stop early.

Besides the answer, the code keeps the current set and the open calls, both at most `n` deep. That is O(n) extra space.
