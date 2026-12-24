## Sort, then swap neighbours

Each value has to fit both of its neighbours. Moving one value to please the left side may upset the right side.

It helps to name the places. An even place must be at most its neighbours: call it a valley. An odd place must be at least its neighbours: call it a peak.

The simplest start is to sort the list. Now every value is at least all the values before it. Leave the smallest one at place 0. Then swap the pairs at places 1 and 2, 3 and 4, and so on.

The picture below does this on the first example. It draws the peaks in a top row and the valleys in a bottom row. Watch the larger value of each orange pair.

<figure data-figure="sorted-pairs"></figure>

Each peak came after both of its new neighbours in the sorted list. So it is at least as large as each of them, and the list zigzags. With an even length, the last value has no pair. It is the largest value, and it already stands on a peak.

The swaps must start at place 1. Starting at place 0 puts the larger value on a valley, and `pair-down` returns `[9, 2]`.

The sort takes O(n log n) time, and the copy takes O(n) space. That is fast enough for 50,000 values. But a sort fixes the order of every two values, and the zigzag only asks about neighbours.

## One pass of local swaps

So skip the sort. Walk the list once from the left, and check each value against the next one. If the pair is in the wrong order for its place, swap it.

The worry is the pair behind. A swap changes the value at place `i`, and place `i - 1` was already checked against the old one. The reason this works is that a swap always moves that value the way its place wants: a valley gets lower, a peak gets higher.

The picture below runs this on the first example. At each orange pair, compare the new value with the one behind it.

<figure data-figure="one-pass"></figure>

### Why nothing behind breaks

Take a peak that is too low. The valley behind it is at most the old peak. The swap brings in a larger value, so the valley is at most the new peak too. A valley that is too high is the same argument, turned over.

So after each step, every place up to `i` is finished. No step ever has to go back. Making the choice that is right for one pair, and never undoing it, is called a greedy method.

### Why every pair needs a check

It is tempting to check only the pairs that start at an even place. Each valley is then at most the value after it. The picture below tries that on the same list.

<figure data-figure="even-only"></figure>

The pairs between were never checked, and one of them is wrong. The smallest failing case is `rising-three`: `[1, 2, 3]` comes back unchanged, but 2 is not at least 3.

### Cost

There are `n - 1` pairs, and each takes one check and at most one swap. That is O(n) time. The code works on a copy, which takes O(n) space. If you may change `nums` itself, the extra space is O(1).
