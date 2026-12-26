## Search for each double

A value can play two parts. In a list with 3, 6 and 12, the 6 could be the double of 3, or the first of a pair with 12. Pick wrong, and a list that can be split looks impossible.

So look for a value with no choice. Call a value's distance from zero its size: -6 is larger in size than -3. A double is always larger in size than the first of its pair. (Zero is the one exception. It pairs with another zero.)

Now take the smallest value left, by size. To be a double, it would need a value half its size, and nothing that small is left. So it must be the first of a pair, and it needs its own double.

The plain method follows this directly. Sort by size, take the smallest, search the rest for its double, and take both out. The picture below runs it on `[-6, -3, 12, 6]`. Watch each pair being forced.

<figure data-figure="forced"></figure>

The answer is right, but the work repeats. With 30,000 values there can be 15,000 searches, each reading thousands of values. That is O(n²) time, up to about 225 million looks. The space is O(n).

## Pair all the copies at once

The search asks one question again and again: is there a copy of this value left? A count of each value answers it in one look. It also settles every copy of a value together.

1. Count the copies of each value.
2. Walk the different values in order of size.
3. If `copies` of a value are left, they all need a double. Return `false` if the double has fewer copies than that.
4. Otherwise, take that many doubles away and move on.

The picture below runs this on `[2, 4, 4, 8]`. Watch the two copies of 4 go to different pairs.

<figure data-figure="sweep"></figure>

### Why the answer is right

If the walk reaches the end, every copy is in a pair. If it stops early, nothing before that point was a choice. Any other split would have to make the same pairs, and it would run short at the same place.

<figure data-figure="runs-short"></figure>

Zero comes first and is its own double, so its check always passes, even with three zeros. That is still safe. The list has an even length, so an odd number of other values is left, and one of them must run short.

### Two traps

Plain ascending order looks natural, but it starts at the wrong end of the negative values. The picture below runs it on `[-6, -3, 12, 6]`, where it calls -6 the first of a pair.

<figure data-figure="plain-order"></figure>

A set in place of the counts fails too. It forgets that 4 appears twice in `[2, 4, 4, 8]`.

<figure data-figure="lost-copy"></figure>

### Cost

Counting `n` values with a hash map takes O(n). Sorting the different values takes O(n log n) at most, and the walk does constant work for each. That is O(n log n) time in total. The counts hold at most `n` different values, so the space is O(n).
