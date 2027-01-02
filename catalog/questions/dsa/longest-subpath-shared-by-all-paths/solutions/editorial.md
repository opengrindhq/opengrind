## Try every length from the longest down

We know neither how long the shared run is nor where it sits. It can start at a different place on every route.

The simplest way is to guess the length. No run is longer than the shortest route, so start there. Cut the first route into every run of that length and put them in a set. Do the same for each other route, and keep only the runs that are in both sets. If any run is left at the end, its length is the answer. If not, try one shorter.

The picture below walks the first example. Watch the kept runs: at length 3 the last route leaves none, and at length 2 one stays.

<figure data-figure="every-length"></figure>

It is correct, because every longer length was tested first. Call the total length of all routes T, and the shortest route s. One test copies up to T runs, each up to s cities long. There can be s tests, so the time is O(T × s²). The sets take O(T × s) space. Two routes of 50,000 cities are far too slow.

## Binary search on the length

One test tells us more than we used. Say a run of 3 is on every route. Cut off its last city, and the run of 2 that is left is on every route too. So if a length works, every shorter length works.

It holds the other way as well. If no run of 5 is shared, no run of 6 can be, because it would hold a shared run of 5.

So the lengths split once: those that work, then those that fail. Test the middle one, and a whole side is settled. This is binary search on the answer. The picture below finds a length from 0 to 6 in three tests.

<figure data-figure="halving"></figure>

Round the middle up. When `lo` and `hi` are neighbours, rounding down gives `lo` again. If `lo` works, nothing moves and the loop never ends. The test `two-same-single`, with two routes of one city, catches it.

There are now about log s tests, so the time is O(T × s × log s). Each test still copies every run in full, so the sets still take O(T × s) space. That copying is what is left to fix.

## Binary search on the length, with hashed runs

To compare runs without copying them, give each run a number. The same cities in the same order must always give the same number. We must also get it without reading the run.

Ordinary digits show how. In 1234, the last three digits are 1234 − 1 × 1000 = 234. Two numbers we already had, and one subtraction.

A route works the same way, with 131 in place of 10. Walk each route once and save the number of every front, meaning its first 1, 2, 3 cities and so on. A run's number is then the front that ends with it, minus the front before it times 131 once for each city of the run. This is a rolling hash.

In the picture below, the run 1, 2 is on both routes. On the second route another city comes before it, but both give 265.

<figure data-figure="run-number"></figure>

### Keep the numbers small

On long routes these numbers grow without end. So keep only the remainder after dividing by a fixed prime, called the modulus. Equal runs still give equal numbers, but now two different runs can clash.

One modulus of 67 million isn't enough. Two routes of 50,000 cities make billions of pairs of runs. On the test `large-two-routes`, one modulus alone returns a length in the tens of thousands, and the answer is 300. So work out a second number with another base and another modulus, and compare both together. A clash is still possible, but very unlikely.

### Why it finds the longest

Equal runs always match, so a length that works is never missed. A length that fails passes only if two different runs clash in both numbers. The binary search then needs only what we showed above: the lengths split once.

Every route must take part in each test. Leave out the last one, and the test `trap-last-route` returns 2, not 1.

### Cost

Saving the front numbers takes O(T) time. Each test works out at most T run numbers, each in constant time, and there are about log s tests. With hash sets that is O(T × log s). The C++ code uses ordered sets, which add a log factor. The saved numbers and the sets take O(T) space.
