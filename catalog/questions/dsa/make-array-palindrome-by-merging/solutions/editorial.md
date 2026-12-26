## Settle the two ends first

Any two neighbours can be merged, so there are many ways to start. The hard part is knowing which merge is never wasted.

The simplest way is to try every plan. Each gap between two neighbours is either merged away or kept. An array of `n` values has `n - 1` gaps, so there are 2^(n-1) plans. For 30 values that is already over 500 million, and `n` can be 100,000.

### The merge no plan can skip

Look only at the two ends. In a palindrome they are equal. A merge only adds, because every value is positive, so an end can stay or grow but never shrink.

So when the ends differ, **the smaller end cannot stay as it is**. It must grow, and an end has only one neighbour to merge with. The picture below shows this on the first example.

<figure data-figure="forced-merge"></figure>

That decides every step. Put one pointer on each end and repeat until they meet or pass:

1. If the ends are equal, settle them. Move both pointers in, with no merge.
2. If they differ, merge the smaller end into its neighbour. Count one merge, and move that pointer in.

The picture below runs this on `[5, 1, 1, 2, 4]`. The smaller end is first the 4 on the right, then the 5 on the left.

<figure data-figure="ends-in"></figure>

Moving two positions toward each other like this is called two pointers. Taking one safe step at a time, and never going back, is called greedy.

### Why it is the fewest

When the ends differ, every plan that works makes the merge we make. So it is never wasted.

When the ends are equal, settling them is safe. Suppose a plan merges both of them further in. Split that same value off each end again. The array still reads the same both ways, and the plan has fewer merges. The same reasoning then holds for the values between them.

If the pointers meet, one value is left in the middle, and it needs no partner. If the pointers pass, the last pair was equal.

Three details break a near miss:

- **Counting an equal pair as a merge.** On `pair-equal`, `[5, 5]`, that returns 1. Nothing was merged, so the answer is 0.
- **Keeping sums in 32 bits.** A sum can reach 10^14, so use 64-bit integers.
- **Always merging the left end.** On `trap-left`, it takes 4 merges instead of 2, as the next picture shows.

<figure data-figure="always-left"></figure>

### Cost

Each step moves at least one pointer in, so there are at most `n - 1` steps of constant work. That is O(n) time, where trying every plan doubled with each extra value. The working copy of the array takes O(n) space. The copy holds the sums, so the input is not changed.
