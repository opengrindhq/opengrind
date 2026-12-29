## Raise the target one step at a time

New stations help several cities at once, so where you put one decides how far the rest go. There are far too many ways to place `k` of them to try them all.

Turn the question around. Pick a target power and ask: how many new stations bring every city up to it? If the count is at most `k`, the target fits. That question can be answered in one walk.

Walk the row from left to right and settle one city at a time. Suppose city `i` is short. Every city before it already has enough. Its missing stations can stand anywhere from city `i - r` to city `i + r`. The picture below compares those places.

<figure data-figure="furthest-right"></figure>

So build in city `i + r`, or in the last city when the row ends sooner. Taking the best local choice at each step like this is called a greedy algorithm.

The picture below checks two targets on the first example. Watch city 2: the station built for city 0 has already lifted it.

<figure data-figure="walk"></figure>

Now start from the weakest city's power and raise the target by one until it needs more than `k`. The picture below does this on the fourth example.

<figure data-figure="raise"></figure>

It is correct, but slow. A station is written onto up to `2r + 1` cities, so one check costs O(n × r). There can be `k` checks, and `k` goes up to a billion. That is O(k × n × r) time and O(n) space.

## Search the answer and place stations greedily

Both parts can be made faster: the check itself, and the number of checks.

### A check that rewrites nothing

First, the starting powers. Keep running totals of the stations, called prefix sums. The power of a city is then one total minus another.

Next, the walk. New stations built for city `i` reach every city from `i` to `i + 2r`. We visit those cities next, in order. So carry one number, `extra`: how many new stations reach the city we are at.

When `s` stations are built, add `s` to `extra`. Then write `-s` at city `i + 2r + 1`, the first one they miss. On arriving there, the note takes them off again. Notes of where a range starts and ends are called a difference array.

The picture below checks the same two targets on the first example, now with notes.

<figure data-figure="carry"></figure>

The builds are the same as before, but each city now costs constant work.

### Fewer checks

A higher target never needs fewer stations. So the targets split once, into those that fit and those that don't. We want the last one that fits.

Keep `lo` and `hi`, with the answer always between them. `lo` starts at the weakest power. `hi` starts at that plus `k`, because `k` stations lift one city by at most `k`. Check the target in the middle, `mid`.

- If it fits, move `lo` onto `mid`, which may be the answer.
- If it doesn't, move `hi` to `mid - 1`.

<figure data-figure="halve"></figure>

Halving a range of possible answers like this is called binary search on the answer. Three checks replace the five it took before.

Round `mid` up. When `lo` and `hi` are neighbours, rounding down gives `mid = lo`. If that fits, nothing moves and the loop never ends.

### Why the walk never builds too many

A short city must get its missing stations from somewhere, so that count is forced. Only their place is a choice. The furthest right place helps every later city that any other place would help. So no other plan leaves the rest of the row better off.

Building in the short city itself breaks this. With stations 5, 0, 5, range 1 and `k = 4`, that version returns 7. All four stations in the middle give 9.

### Cost

Each check walks the row once. The range of targets has `k + 1` values, so halving takes about 30 checks when `k` is a billion. That is O(n log k) time. The powers and the notes take O(n) space.

Powers pass 10 billion on the largest tests, so C++ and Java need 64-bit integers.
