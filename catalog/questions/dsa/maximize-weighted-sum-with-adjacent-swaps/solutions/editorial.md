## Try every set of swaps

One swap is easy to judge. The hard part is that a swap uses up two values, and a better swap may have needed one of them.

Start with what one swap does. The left value moves one place right, so it counts once more. The right value moves one place left, so it counts once less. Nothing else moves. So the score changes by `arr[i] - arr[i + 1]`, wherever the pair stands.

<figure data-figure="one-swap"></figure>

So a swap helps exactly when the left value is larger. The tempting rule is to go from the left and swap every such pair we meet. The picture below tries it on `[3, 8, 6, 2, 1]`. Watch what the first swap uses up.

<figure data-figure="first-drop"></figure>

No pair is safe to swap just because it helps. So we try both choices at each value. Swap it with the next, and move on by two. Or leave it, and move on by one. Keep the larger gain, and add it to the score with no swaps.

The next picture does this on the first example. Each box lists the values still to decide, and boxes lower down are answered first. Watch for the two orange boxes.

<figure data-figure="choices"></figure>

This is correct, because every allowed set of swaps is one path down the tree. But 6 and 1 are worked out twice, in a list of only four values. Each extra value multiplies the work by about 1.6, so the time is exponential, within O(2^n). The space is O(n), for the calls waiting on each other.

## Best disjoint pairs

The largest gain depends only on which values are still to decide, not on how we got there. So work out each answer once and write it down.

Bring in the values from the left, one at a time. Let `gain[k]` be the largest gain from swaps among the first `k` values. The newest value gives two choices:

- **Leave it.** Nothing is added, so the gain is `gain[k - 1]`.
- **Swap it with the value before.** Both are used, so the gain is `gain[k - 2]` plus their difference.

The larger one goes in the box. Solving each smaller question once and building on its answer is called dynamic programming.

The picture below fills the boxes for `[3, 8, 6, 2, 1]`. Watch the two arrows into each new box. The blue box is where the larger gain came from.

<figure data-figure="fill"></figure>

When 2 comes in, swapping it with 6 builds on the box for 3 and 8. The earlier swap of 8 and 6 is dropped, with no need to undo anything.

### Why nothing is missed

The newest value is either swapped with the one before or left alone. There is no third way. Both arrows start at boxes that already hold the best gain for their values. So the larger of the two is the best for this box too.

Taking the biggest gain first fails as well. On `[10, 7, 3, 0]` the middle pair gains 4, the most of any pair. But it blocks the pairs on both sides, which gain 3 each. That rule scores 37, and the answer is 39.

### Cost

One pass adds up the score, and one pass fills the boxes with constant work each. That is O(n) time. The row of boxes takes O(n) space. Each box reads only the two before it, so two numbers would do.

The score can pass 10^13 in size, so C++ and Java need a 64-bit total.
