## Find the rightmost copy and remove it, until none are left

A copy can appear that was not there at the start. In `1 1 2 2` with pattern `1 2`, there is only one copy. Removing it brings the outer `1` and `2` together, and they make a second one.

The direct way is to do what the question says. Copy the letters into an array. Search from the end for the first copy you meet, and remove it. Then search the shorter array from its end again. Stop when a search finds nothing.

The picture below runs this on `24 1 1 2 2 25`. Watch the two blue letters: they were apart until the removal.

<figure data-figure="round-by-round"></figure>

It is correct, because every removal follows the rule exactly.

### Cost

Let `n` be the number of nodes and `k` the length of the pattern. There are at most `n / k` removals. Each search may compare up to `k` letters at each of `n` positions. That multiplies to O(n²) time, with O(n) space for the array.

Much of that work is repeated. After a removal, the letters to its right are read again, though they held no copy a moment ago.

## Read once, from the end

Read the letters from the last to the first, and keep the ones not removed so far. The kept letters never hold a copy. So a new copy must start with the letter just read:

1. Keep the letter.
2. If the newest `k` kept letters spell the pattern, remove them.

Letters come and go at one end only, so the kept letters are a stack. The newest is on top, and from the top down they read in list order.

The picture below reads the same list. Watch the kept `2`: it waits while a copy is removed above it, and then a `1` lands on it.

<figure data-figure="read-once"></figure>

### Why it finds every copy

A new letter can complete only one copy, the one that starts with it. The check sees that copy at once. After a removal, the kept letters are back to a state they were in before, and that held no copy.

A copy made by a removal needs no special case. The next letter lands on whatever the removal left on top, which is how the two sides join.

### Why it removes the right copy first

Every copy still to come starts with a letter further left. So the first copy completed is the one that starts furthest right. This matters when copies overlap, as in the first example.

<figure data-figure="overlap-from-end"></figure>

### Two traps

Reading from the front looks just as good, but it completes the left copy first. On the first example it leaves `5 4 24` instead of `4 5 24`.

<figure data-figure="overlap-from-front"></figure>

The other trap is to scan the original list once and jump past each copy. It never compares the letters that a removal brings together.

<figure data-figure="no-second-look"></figure>

### Building the answer

Take the kept letters from the oldest to the newest, and put each one at the front of the new list. The newest ends up as the head. If nothing was kept, the answer is an empty list.

### Cost

Each of the `n` letters is kept once, and each check compares at most `k` letters. So this is O(n · k) time and O(n) space.

When the pattern is short, that is close to one plain read of the list. When `k` is about half of `n`, `n · k` is no better than the first approach's bound.
