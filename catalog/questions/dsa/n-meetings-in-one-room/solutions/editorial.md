## Take the meeting that finishes earliest

When two meetings clash, only one can have the room. But which one? The wrong choice can block several others later.

We could try every group of meetings and keep the largest one with no clash. That is correct. But each meeting is either in or out, so `n` meetings make 2ⁿ groups. Thirty meetings already make about a billion. We need a way to choose without going back.

Look at three meetings from the fourth example: 1 to 3, 3 to 5 and 0 to 8. All of them need the room at 3, so only one can have it. The picture below compares the free time each would leave.

<figure data-figure="free-time"></figure>

Only the end matters. Whatever fits after a later end also fits after an earlier one. So give the room to the meeting that ends first.

That turns the search into one pass. Sort the meetings by end, and remember one number, `last_end`, where the last taken meeting ends. If the next meeting starts after `last_end`, take it and move `last_end` to its end. Otherwise it clashes, so skip it.

Watch the closed part grow in the picture below. Each meeting is compared with its edge and with nothing else.

<figure data-figure="walk"></figure>

Making the choice that looks best now, and never going back, is called a greedy algorithm.

### Why it is safe

Take any best set of meetings, and look at its earliest one. Swap it for the meeting that ends first of all. The new one ends no later, so it clashes with nothing else in the set, and the count is the same. Now repeat the argument on the meetings that start after that end.

One comparison is enough because of the sort. Every meeting still to come ends at `last_end` or later. If it also starts at `last_end` or before, both meetings need the room at `last_end`.

### Three near misses

Sorting by start looks just as natural. The picture below runs it on a long meeting, 0 to 10, over two short ones.

<figure data-figure="earliest-start"></figure>

Taking the shortest meeting first fails too. A short meeting can sit across two longer ones that don't clash with each other.

<figure data-figure="shortest"></figure>

The last slip is testing `start >= last_end`. Here a meeting that starts as another ends clashes with it. On `starts = [0, 5]` and `ends = [5, 6]` that test returns 2, but the answer is 1.

### Cost

Sorting takes O(n log n) time. The pass after it does constant work for each meeting, so the sort decides the total. The code sorts a list of positions, so that each start stays with its end. That list takes O(n) space.
