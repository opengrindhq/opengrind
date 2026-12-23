## Build every arrangement, then drop repeats

The hard part is the repeats. With two 2s in the list, swapping them gives an ordering that looks exactly the same.

The simplest plan ignores that at first. Treat every copy as a separate item and build every ordering of the list. For `n` values there are n × (n - 1) × … × 1 of them, which is written n!.

Then drop the repeats. Keep a set of the orderings already seen, and add an ordering to the answer only when it is not in the set. The picture below runs this on the first example. Watch what happens under the second 2.

<figure data-figure="every-order"></figure>

Nothing is missed, because every ordering is built. But half of the six were thrown away. On eight equal values it is far worse: 40,320 are built and one is kept.

Building one ordering takes `n` steps, so the time is O(n × n!). When the values all differ, the set holds every ordering, so the space is O(n × n!) too.

## Backtrack, skipping a repeat that would repeat a branch

The two 2s cause trouble only when they compete for the same place. If the first 2 was already tried there, the second 2 can only build the same arrangements again. So try each different value once in each place, and no repeat is ever built.

Fill the places from left to right. Take a value that isn't used yet, fill the rest, then put it back and try the next one. This is backtracking. A `used` flag for each value says whether it is in the arrangement now.

Sort the list first, so equal values are neighbours. Then one check finds a repeat: the value equals the one before it, and that one is free.

The picture below runs this on the same example, over the same tree. Each time the second 2 comes up, look at the first 2 in the list. Grey means it is in use.

<figure data-figure="skip-repeats"></figure>

### Why the check asks if the first copy is free

Each place goes through the list in order, so it reaches the first 2 before the second.

- **The first 2 is free.** It already had its turn in this place and was put back. Its branch holds everything the second 2 could start, so skip.
- **The first 2 is in use.** It sits in an earlier place, so it never competed for this one. Taking the second 2 is something new.

So equal copies always go in from left to right. Each arrangement can be built in only one way, and none is lost. With three or more equal values, the same check allows only the leftmost free copy.

### The skip that goes too far

It is easy to leave out the second half of the check, and skip every value that equals the one before it. The picture below does that. The red boxes on the right are real answers.

<figure data-figure="skip-too-much"></figure>

The second 2 is never taken, so no arrangement is ever finished. The same slip returns nothing on `[4, 4, 1]`, which has three arrangements.

Forgetting to sort breaks the check the other way. In `[0, -1, 0]` the two 0s are not neighbours, so neither is skipped and every arrangement comes out twice.

### Cost

When every value is different, all n! arrangements are in the answer, and each takes O(n) work to build and copy. So the time is O(n × n!). Besides the answer, the code keeps the sorted list, the flags, the current arrangement and the open calls, at most `n` deep. That is O(n) extra space.
