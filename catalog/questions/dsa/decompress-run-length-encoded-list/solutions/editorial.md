## Walk the pairs

Every number in `nums` looks the same, but a number can be a count or a value. The other thing to settle is where each pair's copies go in the answer.

One slow way is to fill the answer one position at a time. For position 5, walk the pairs from the front and add up their counts. Stop at the pair whose copies reach position 5, and write its value. The next position starts again from the first pair. The answer can hold 5,000 numbers and there can be 50 pairs, so that is up to 250,000 looks at a pair.

That search is not needed. The pairs come in the same order as their copies in the answer. So when we reach a pair, all the copies before its own are already written, and its place is the end of the answer so far.

So walk the pairs once. For each pair, read the count, read the value, and add that many copies at the end. The picture below runs the second example. Watch where each pair's copies start.

<figure data-figure="expand"></figure>

### Why it's correct

After each pair, the answer holds the copies of every pair so far, in order. The next pair adds its copies after them, so this stays true. After the last pair, the answer holds the copies of all the pairs.

Each pair starts at an even position of `nums`, counting from 0. So `i` moves from 0 to 2 to 4, with the count at `i` and the value at `i + 1`. The length is always even, so no count is left without a value.

### Three near misses

The first is to add up the copies of each value, then write each value once. That looks tidy, but one value can be in two pairs with another value between them. The picture below runs this mistake on `[1, 5, 1, 3, 2, 5]`.

<figure data-figure="merge-equal"></figure>

The second is to sort the answer. On `[2, 6, 1, 9, 3, 8]` that returns `[6, 6, 8, 8, 8, 9]` instead of `[6, 6, 9, 8, 8, 8]`. The first two examples would catch it too, but a list whose values already rise would not.

The third is to read the value first and the count second. On `[4, 1, 1, 4]` that writes one 4 and then four 1s. The right answer is four 1s and then one 4.

### Cost

Let `m` be the length of the answer. Every count is at least 1, so there are never more pairs than copies. Writing the copies is most of the work, and the time is O(m).

No solution can do better, because the answer itself has `m` numbers to write. At most that is 50 pairs of 100 copies, or 5,000 numbers. The answer takes O(m) space, and the extra space is O(1).
