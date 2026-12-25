## Find each value a partner

The pairs can join any two values, however far apart they sit. A list of 20 values can already be split into pairs in more than 600 million ways, so trying every split is hopeless.

We don't have to. Take the first value and scan to its right for one that makes a multiple of `k`. Take both, then do the same for the next free value. If a scan finds nobody, the answer is `false`.

The picture below runs this on `arr = [8, 7, 3, -1, 13, 10, 9, 5]` with `k = 6`. The grid has a cell for every pair. Watch how each pair made rules out every other pair of its two values.

<figure data-figure="find-partner"></figure>

Taking the first fit looks greedy, but it is safe. Here 7 could pair with -1 or with 5. Those two differ by 6, so any value that fits one fits the other. Whichever 7 leaves behind can do the same job.

Each scan may cross most of the list. For 100,000 values that can mean over 2 billion sums. This is O(n²) time, and O(n) space to mark the values already used.

## Count values by leftover

The safety argument hides a better idea. Values such as -1 and 5 are interchangeable because dividing by 6 leaves 5 for both. So only that leftover matters, not the value or its place in the list.

Put each value in a group by its leftover, from 0 to `k - 1`, and keep only the size of each group. A negative value works the same way: -1 is 5 more than -6, so it joins group 5.

<figure data-figure="count-groups"></figure>

Two values make a multiple of `k` when their leftovers add up to 0 or to `k`. So group 1 can pair only with group 5, and group 2 only with group 4. Two such groups must be the same size.

Some groups can pair only with themselves. Group 0 is always one, and so is group `k / 2` when `k` is even. Such a group must split into twos, so its size must be even.

The picture below checks every group.

<figure data-figure="match-groups"></figure>

The leftover has a standard name, the remainder, and working with remainders alone is called modular arithmetic.

### When the answer is false

One failure is two partner groups of different sizes. With `arr = [2, 5, -3, 6]` and `k = 4`, two values leave 1 and nobody leaves 3.

<figure data-figure="no-partner"></figure>

The other failure is easy to miss. With `arr = [2, 1, 3, 4]` and `k = 4`, every group holds one value, so all the sizes match. But group 0 is its own partner, and one value can't pair with itself.

<figure data-figure="left-alone"></figure>

### Why it's correct

If a check fails, some value has no partner in any split. If every check passes, we can build the split: pair each group off with its partner, and the self-partnered groups among themselves. So the checks say exactly when a split exists.

Watch the negatives in code. In C++, Java and JavaScript, `-7 % 5` is -2, not 3. Adding `k` and taking `% k` again gives the right group. Python's `%` already does.

### Cost

Counting visits each value once, and checking visits each of the `k` groups once. That is O(n + k) time. The counts take O(k) space.
