## Sort by parity

The evens and odds arrive mixed together. Each number has to end up on the right side of all the numbers of the other kind.

A sort can do that, but not a sort by size. Sorting `[9, 8, 1, 2]` by size puts 1 before 2, and an odd number must not come before an even one. Only the parity of a number counts: whether it is even or odd.

So give every number a key, its remainder when divided by 2. An even number gets 0 and an odd number gets 1. Then sort by the key alone. The picture below does this on the first example. Watch the keys appear under the numbers, then see what the sort does with them.

<figure data-figure="by-parity"></figure>

This is correct, because every 0 comes before every 1. The sort takes O(n log n) time, and the list of keys takes O(n) space.

But the sort is built to put many different keys in order. Here there are only two keys, so there are only two groups to make. That should not need a sort.

## Swap from both ends

We don't know how many evens there are, so we don't know where the odds should start. But we do know the two ends. The front of the answer is for evens, and the back is for odds.

So a number at the front that is already even can stay. A number at the back that is already odd can stay too. If the front holds an odd number and the back holds an even one, each is on the side the other needs. One swap settles both.

Keep a position `left` at the first number and `right` at the last. Each step does one of three things:

- The number at `left` is even. It is settled, so move `left` on.
- Both numbers are odd. The one at `right` is settled, so move `right` inward.
- The number at `left` is odd and the one at `right` is even. Swap them, then move both.

Two positions that move toward each other like this are called two pointers. The picture below runs them on the first example. Watch the colours grow in from both ends: a coloured number is never looked at again.

<figure data-figure="both-ends"></figure>

### Why it's correct

Everything before `left` is even, and everything after `right` is odd. That is true at the start, when there is nothing on either side. Each of the three steps keeps it true.

The loop stops when the pointers meet or cross. If they meet, one number is left between the evens and the odds. It fits there whichever it is, so it needs no check.

Stopping there matters. A common version first runs `left` past every even number, then runs `right` past every odd one, then swaps. If it doesn't check that `left` is still before `right`, it can swap once too often. On `[9, 8, 1, 2]` it reaches `[2, 8, 1, 9]`, which is right, and then swaps the 8 and the 1.

### Cost

Each step moves at least one pointer inward, so there are fewer than `n` steps. Each step does constant work, so this is O(n) time. The swaps happen inside the list, and only two positions are stored, so it is O(1) extra space.
