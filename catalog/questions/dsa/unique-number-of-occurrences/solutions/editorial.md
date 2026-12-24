## Count each value by scanning

The list gives us values, but the question is about counts. So we first need how many times each value appears.

The simplest way is to take the different values one at a time. For each one, read the whole list and count the matches. Then check whether any two counts are equal.

The picture below walks the fourth example, `arr = [4, 5, 6, 6, 4]`. The grid has a row for each different value. Watch a whole row fill at each step, even when only one number matches.

<figure data-figure="scan-each-value"></figure>

It is correct, because every value gets a full count. But when all `n` numbers are different, it makes `n` scans of `n` numbers. That is O(n²) time. The counts take O(n) space.

## Sort, then count the runs

The scans are long because equal values are spread out. Sort a copy of the list, and they stand side by side. Each group of equal neighbours is called a run, and its length is that value's count.

The picture below walks the third example, `arr = [0, 6, 0, 6, 0, 6, 0]`. Watch for the box where each run ends.

<figure data-figure="sorted-runs"></figure>

A run ends when the next value differs, or when the copy ends. Forget the second case, and the last run is never counted. On `arr = [5, 5, 8, 8]` that mistake keeps only one count and returns `true`. The answer is `false`.

Sorting takes O(n log n) time, and the walk after it is O(n). The sorted copy takes O(n) space.

## Count with a map, then check the counts

We can count every value at once if each number can find its own count straight away. A map from value to count does that. A map like this is called a hash map: it reaches the entry for a value in one step on average.

So walk the list once and add one to each number's entry. The picture below does this on the fourth example again. Each number is read once, and only its own entry changes.

<figure data-figure="count-once"></figure>

Now the values have done their job, and only the counts matter. Put the counts in a set, which keeps one copy of each number. An equal count adds nothing, so the set ends up smaller than the number of counts.

The next picture adds the finished counts one at a time. Watch the set when the last count goes in.

<figure data-figure="check-counts"></figure>

### Why it's correct

The map has exactly one count for each different value. If all the counts differ, each one adds to the set, and the two sizes match. If two are equal, the second adds nothing, and the set is smaller.

Repeated values are fine by themselves. On `arr = [4, 4, 9, 9, 9]` the counts are 2 and 3, so the answer is `true`. A check for repeats in the list itself says `false`.

Negative values need no special care, because the map uses the value itself as its key. An array of counts indexed by value does need care. In Python, index -1 means the last place. On `arr = [1000, 1000, -1, 3, 3]` with 1,001 places, -1 is counted as 1000, and the wrong answer `true` comes back.

### Cost

Each number takes one map update, and each count is added to the set once. Both take constant time on average, so this is O(n) time. The map and the set can hold one entry for each different value, so it is O(n) space.
