## Sort, then read the odd ones out

When you meet a value, you can't tell whether its twin is still to come. The two copies can sit anywhere in the list.

Sorting fixes that. Equal values end up side by side, so a value's twin can only be in the next box. Read the sorted list from the left, and compare each value with the one after it. If they match, skip both. If they don't, or if nothing comes after it, the value is a single.

The picture below sorts the third example, `nums = [3, 5, 7, 3, 1, 5]`. Watch how far `i` moves: two boxes past a pair, one past a single.

<figure data-figure="sorted-walk"></figure>

Moving two boxes after a single is the usual slip. It jumps over a value that was never checked.

Sorting takes O(n log n) time, and the sorted copy takes O(n) space. The question allows neither.

## Count each value in a hash map

A hash map, a table that finds a value's entry in one lookup, removes the sort. Read the list once and count each value. Then read the counts, and keep the values counted once.

<figure data-figure="value-counts"></figure>

Two passes of constant work per item make O(n) time, so this is fast enough. But the map holds an entry for every different value, about half the list. That is O(n) space, and the question asks for a fixed amount.

## Pairs cancel, then split on a bit

We need pairs to disappear without remembering any value. Exclusive-or, written `^`, does that. Folding a value into a running `total` flips the bits of `total` where the value has a one. Folding the same value in again flips them back.

So fold in the whole list. Watch what is left when every pair is crossed out.

<figure data-figure="cancel-pairs"></figure>

The two singles are left, but mixed together: `total` is 7 ^ 1 = 6. That is not an answer yet. It does tell us where they differ, because a bit of `total` is a one only where exactly one of them has a one.

**One such bit is enough to pull them apart.** Call it `low`, and split the list into the values that have a one there and the values that have a zero. The singles go to different groups. Both copies of a pair have the same bits, so they always go to the same group and cancel there.

Any one of `total` would do. The lowest is easy to get: `total & -total` keeps the lowest one and clears everything else. Below, only the blue group is folded into `first`.

<figure data-figure="split-groups"></figure>

### Why it is correct

The two singles are different values, so `total` is never zero and `low` always exists. The blue group holds one single and some whole pairs, so `first` ends as that single. Folding `first` into `total` removes it, which leaves the other one.

Negative numbers need no special case, as they are rows of bits too.

### Two mistakes

Splitting into odd and even numbers looks simpler, but the singles may agree in their last bit. In the list above, every value is odd, so the split separates nothing. The test `trap-same-parity` catches it: with 10 and 6 both even, the odd group cancels to 0.

In C++, `-total` overflows when `total` is the smallest 32-bit integer. The C++ code negates an unsigned copy instead. The test `total-is-smallest-int` has that total.

### Cost

Each pass does constant work per value, so two passes are O(n) time. Only a few numbers are kept, whatever the length of the list, so it is O(1) space.
