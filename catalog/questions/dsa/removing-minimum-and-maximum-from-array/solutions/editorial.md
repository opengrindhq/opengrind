## Try every cut

The two values to delete can sit anywhere, but we can only delete from the ends. So other values have to go too. The question is how many, and from which end.

The order of the deletions doesn't matter. Only two numbers do: how many go from the front, and how many go from the back. So try every pair of numbers. For each pair, collect the deleted values and check that both the smallest and the largest are among them.

The picture below runs this on the fourth example. Each cell of the grid is one pair, and its number is the total deletions. Each step tries one row. Watch which cells get tinted: those cuts remove both values.

<figure data-figure="every-cut"></figure>

No pair is skipped, so the lowest tinted number is right. But there are about n²/2 pairs, and each one collects up to n values. That is O(n³) time and O(n) space, far too slow for 100,000 values.

Look at the tinted cells again. They form three blocks, and each block has its lowest number in its top left corner. If we can go straight to those corners, we need no grid.

## Compare three cuts

The corners depend only on where the two values sit. So first find their positions. One pass is enough: keep the position of the smallest value so far and of the largest so far.

<figure data-figure="find-both"></figure>

Call the earlier position `first` and the later one `second`. It doesn't matter which of them holds the smallest value, because both must go.

Each of the two values leaves from the front or from the back. That gives three cuts worth counting, for a list of `n` values:

- **Both from the front.** The cut must reach `second`, which takes `second + 1` deletions.
- **Both from the back.** The cut must reach `first`, which takes `n - first` deletions.
- **One from each end.** The front cut stops at `first` and the back cut stops at `second`. That takes `(first + 1) + (n - second)` deletions.

The picture below makes these three cuts on the same grid. Watch what each one crosses out: cells that make the same cut and then delete even more.

<figure data-figure="three-cuts"></figure>

### Why nothing is missed

There is a fourth way to choose: the earlier value from the back and the later one from the front. But a back cut that reaches the earlier value has already passed the later one. So this is never cheaper than taking both from the back.

Every cut that works therefore contains one of the three. The smallest of the three is the answer.

The easy mistake is to forget the third cut. On `[4, 6, 1, 3, 2, 5, 9, 7]`, clearing from one end only takes 6 deletions. Three from the front and two from the back take 5.

With a single value, `first` and `second` are both 0. The third cut then counts that value twice and gives 2. The other two give 1, so the smallest is still right.

### Cost

Finding the two positions reads each value once, and the three counts are plain sums. That is O(n) time. We store a few numbers, so it is O(1) space.
