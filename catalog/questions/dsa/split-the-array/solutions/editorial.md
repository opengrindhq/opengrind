## Count the copies of each value

There are many ways to split a list in half, and we only need to know whether one of them works.

The direct way is to try them all. Choose the values of the first half, put the rest in the second half, and look for a repeat in either. Six values give only 20 choices. A list of 100 gives about 10²⁹, far too many to try.

Most of that work is wasted, because only equal values can get in each other's way. A half can hold one copy of a value, and there are two halves. So each value has two slots, and all we need is how many copies want them.

Read the list once and keep a count for each value. The picture below does this for the first example, `[1, 2, 2, 3, 4, 5]`. Watch what happens at the second 2.

<figure data-figure="find-a-slot"></figure>

### When the answer is false

The next picture reads `[6, 6, 6, 7, 8, 9]`. Watch the third 6.

<figure data-figure="no-slot-left"></figure>

Whichever way we split, two of the three 6s land in the same half. So a third copy settles it, and the code returns `false` at once. It doesn't matter where the copies sit in the list, since a split can put any value in either half.

### Why the rest always works

If no value has a third copy, we can always build the split. This is the part that is easy to forget, because the halves must also be the same size.

<figure data-figure="share-out"></figure>

Each value with two copies gives one to each half. The values left over have one copy each, and there is an even number of them. Half go one way and half the other. If every value has two copies, as in `[5, 5, 9, 9]`, nothing is left over and the halves are already full.

So the count never gives a wrong answer. A third copy makes the split impossible, and without one the split exists.

### Mistakes that look right

- **Counting the different values.** All the values in a half are different, so the list needs at least as many different values as one half has places. That is needed, but it isn't enough. `[1, 1, 1, 2, 3, 4]` has four different values, and its third 1 still has no slot.
- **Refusing any repeat.** `[1, 1, 2, 3]` splits into `[1, 2]` and `[1, 3]`. A second copy is fine.
- **Looking for three equal values in a row.** In `[8, 8, 9, 10, 8, 11, 12, 13]` the third 8 comes later. Counts find it, wherever it is.

### Cost

One pass with one count update for each value takes O(n) time on average. The counts hold each different value once, so they take O(n) space. Here values stop at 100, so there are never more than 100 counts.
