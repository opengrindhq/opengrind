## Compare the smallest reachable sums

A blank can hold any whole number from 1 up, so there is no end to the fillings we could try. Even stopping at the largest sum a full list can have, one blank has up to 100 billion values. With several blanks, every value of one goes with every value of the others. Trying them all is hopeless.

But we only need to know which sums each list can make. Take `nums1` from the first example, `[1, 0, 2]`. The picture below fills its blank four ways.

<figure data-figure="every-sum"></figure>

With the blank at 1, the sum is 4. That is the least this list can reach. Each time the blank goes up by 1, so does the sum. So the list can make 4 and every sum above it.

This gives two kinds of list:

- **A list with blanks** can make its least sum and every larger one. The least is the sum of its numbers plus 1 for each blank.
- **A list with no blanks** has one sum, and it is stuck there.

So count two things in each list: the sum of its numbers and how many blanks it has. That is enough to find the first sum both lists can make.

### Blanks in both lists

The picture below counts the first example. Watch the shorter bar at the last step.

<figure data-figure="both-can-grow"></figure>

Neither list can go below its least sum, so the answer can't be under the larger of the two. The list with the smaller least has a blank, so it can grow to match. The answer is the larger least sum.

### One list is stuck

Now there is only one sum to aim for: the one the stuck list has. Can the other list make it? In the second example it can't, as the picture below shows.

<figure data-figure="stuck-too-low"></figure>

Taking the larger least sum here would return 8, a sum `nums2` can never have. The test `fixed-side-short` catches the same mistake: it returns 12, but the answer is -1.

A stuck list is no problem when the other list starts at or below it. The picture below runs the third example.

<figure data-figure="stuck-in-reach"></figure>

The same check is needed whichever list is the stuck one.

### Both lists are stuck

With no blanks anywhere, nothing can change. The sums are equal already, or the answer is -1.

### Cost

Each list is read once. For lists of `n` and `m` items, that is O(n + m) time. We keep only a few numbers, so it is O(1) space.

Those numbers can be large. A list of 100,000 values of a million each adds up to 100 billion, which doesn't fit in 32 bits. Use a 64-bit integer for the sums.
