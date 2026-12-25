## Build target with reversals

You may reverse any run, as often as you like. An array has a huge number of move sequences, and trying them all is hopeless. So first ask what a reversal is good for.

Reverse a run, and its last item becomes its first. That lets us bring any item forward to an exact place.

So build `target` from the left, working on a copy of `arr` called `items`:

1. Look at the value `target` wants at position `start`.
2. Find that value in `items`, at `start` or later.
3. If it isn't there, return false.
4. Otherwise reverse the run from `start` to where it was found, and move on.

The picture below runs this on the fourth example. Watch the green places: a later reversal never touches them.

<figure data-figure="build"></figure>

### When it gets stuck

The next picture runs the second example. `target` wants two 2s, and `arr` has one.

<figure data-figure="build-stuck"></figure>

A reversal moves items. It never adds one, removes one or changes one. So when the wanted value has run out, no other moves could have helped.

### Cost

For arrays of `n` items, each position may search and reverse up to `n` items. That is O(n²) time. The copy takes O(n) space.

## Sort both and compare

The walk above got stuck for only one reason: `arr` had too few of some value. It never got stuck because of the order. So we can reach **every** order of `arr`, and the order it starts in doesn't matter.

What matters is which values each array holds, and how many of each. Sorting a copy of each array takes the order away and keeps exactly that. The arrays can be made equal when the two sorted copies are the same.

The picture below sorts the fourth example again and reads both copies side by side.

<figure data-figure="in-order"></figure>

### Cost

Sorting takes O(n log n) time, and the copies take O(n) space. It still puts every value in order, which nobody asked for.

## Count occurrences

We only need how many times each value appears. Keep a hash map called `balance`, which goes straight from a value to its count.

1. For each number in `target`, add one to its count.
2. For each number in `arr`, take one away.
3. Return true exactly when every count is zero.

The picture below runs this on the first example. Watch the counts climb with `target` and fall back with `arr`.

<figure data-figure="balance"></figure>

On the second example, the counts don't all come back.

<figure data-figure="balance-off"></figure>

### Why it is correct

At the end, a value's count is how often `target` has it, minus how often `arr` does. If every count is zero, `arr` holds the right items, and reversals can put them in the right order. If some count isn't zero, no move can change that.

### The trap: which values, not how many

It is tempting to compare only the different values in each array. Take `target = [1, 1, 2]` and `arr = [1, 2, 2]`. Both use the values 1 and 2, so that check says true. But `target` needs two 1s and `arr` has one, so the answer is false.

### Cost

Each number is read once, and a map update takes constant time on average. That is O(n) time. The map holds one entry for each different value, so it takes O(n) space.
