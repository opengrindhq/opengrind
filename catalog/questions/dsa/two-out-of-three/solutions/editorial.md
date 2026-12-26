## One tally for the three lists

A value belongs in the answer when two different lists hold it. The hard part is telling two lists from two copies in the same list.

The direct way takes each value of each list and searches the other two lists for it. If either one has it, the value goes in the answer, unless it is there already.

That is correct, but slow. With 100 values in each list, there are 300 values to look for. Each search can read 200 values, so the worst case is 60,000 comparisons.

### Let each list vote

Those searches read the same lists again and again. Turn the question around: let each list tell us what it holds, once.

Keep a tally, which gives each value its number of votes. Read one list at a time. The list adds one vote to every value it holds, however many copies it has. At the end, a value's votes are the number of lists that hold it.

To get one vote per list, first put the list in a set. A set keeps each value once, so extra copies disappear. The tally is a hash map, a table that goes straight from a value to its votes.

The picture below runs this on the first example. Watch 8, which `nums1` holds twice, and then watch what makes an entry turn green.

<figure data-figure="votes"></figure>

### Why it is correct

A list gives a value one vote if it holds that value, and none if it doesn't. So two votes can only come from two different lists. Every value in two lists gets both of its votes, so none is missed.

A value in all three lists gets three votes. That is why the test is "at least 2" and not "exactly 2". In the third example, `20` has three votes and belongs in the answer.

The tally has one entry for each value, so the answer never repeats one.

### When every copy votes

It is tempting to skip the set and add a vote for every copy. The picture below does that on the test `repeated-in-one`.

<figure data-figure="copies"></figure>

### When a list is left out

Another shortcut keeps the values shared by `nums1` and `nums2`, and stops.

<figure data-figure="shortcut"></figure>

The test `first-and-third-only` catches this too: `3` is in the first and third lists, and this version returns nothing.

### Cost

Let `n1`, `n2` and `n3` be the lengths of the lists. Each copy goes into a set once, and each list votes at most once per value. A hash set and a hash map take constant time per step on average, so the time is O(n1 + n2 + n3). For three lists of 100, that is at most 300 values read and 300 votes, instead of 60,000 comparisons.

The sets and the tally hold at most one entry per copy, so the space is O(n1 + n2 + n3). That memory is what we pay for the speed.

The C++ code uses ordered sets and maps, which take a few more comparisons per step. With values up to 100, the difference is small.
