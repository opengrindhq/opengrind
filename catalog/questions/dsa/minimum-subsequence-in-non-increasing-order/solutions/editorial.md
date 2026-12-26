## Sort, then keep until the sum wins

Which numbers to keep is a free choice, so there are far too many picks to look at. Each number is kept or left out, which doubles the count every time. A list of 20 numbers already has over a million picks, and this list can hold 500.

It helps to ask about one size at a time. Can any single number win? If not, can any two? The first size with a winning pick is the size we need.

The picture below does that for `nums = [6, 1, 4, 9, 2]`. Watch which pair ends up green.

<figure data-figure="every-pick"></figure>

The best pick of one number was the largest number. The best pick of two was the two largest. That holds for every size: **among all picks of one size, the largest numbers have the largest sum**. So each size needs one test instead of many.

### The walk

Sort the numbers with the largest first. Keep them one at a time, and add each one to the kept sum. The rest is the total minus the kept sum. Stop as soon as the kept sum is strictly greater than the rest.

Taking the best single choice at each step is called a greedy algorithm. The next picture runs it on `[3, 3, 2, 2, 2]`. Compare the two rows of squares after the second step.

<figure data-figure="keep-adding"></figure>

### Why it's correct

Suppose the `k` largest numbers fail. Any other `k` numbers have a sum that is no larger, so they leave a rest that is no smaller. They fail too, and size `k` is ruled out.

We go through the sizes in order, so the first one that wins is the smallest. Its pick has the largest sum of that size, which settles the choice between winners. The numbers were kept largest first, so they are already in the order to return.

The walk always ends with a win. If every number is kept, the rest is 0, and the numbers are positive. That covers a list with one number: `[7]` returns `[7]`.

### Two near-misses

- **Stopping on a tie.** Testing with `>=` stops the run above at `[3, 3]`, with 6 against 6. The answer is `[3, 3, 2]`.
- **Keeping the larger half of the list.** The size of the pick depends on the sums, not on the length. In `[10, 1, 1, 1, 1, 1]`, the 10 wins alone, but half the list is three numbers. In `[5, 5, 5, 5]`, half the list only ties, and the answer needs three.

### Cost

Sorting `n` numbers takes O(n log n) time. The walk after it keeps each number at most once, so it takes O(n), and the sort decides the cost. The sorted copy and the answer take O(n) space.
