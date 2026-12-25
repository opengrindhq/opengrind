## Cut at each third of the total

There are many ways to place two cuts, and each one gives three sums to compare. Trying every pair of cuts takes O(n²) time. For 50,000 numbers that is over a billion pairs.

But we don't have to guess what the parts add up to. Three equal parts that cover the whole array must share its total. So each part adds up to exactly a third of it. Call that the target. If the total doesn't divide by 3, no split exists, and we return `false` at once.

Now the cuts are easy to find. Walk from the left and add numbers to the open part. When its sum reaches the target, cut there and start the next part from 0.

The picture below runs this on `arr = [2, 1, -4, 4, 3, 5, -2]`. The total is 9, so the target is 3. Watch the row of sums: a green sum closes a part.

<figure data-figure="cut-walk"></figure>

Part 3 needs no check. The first two parts take two targets out of three, so the rest must add up to the last one. We only need to make sure it isn't empty, so the walk never cuts after the last number.

This is a greedy method: it takes each cut at the first chance and never goes back. The sum from the start up to a place is called a prefix sum. Our two cuts sit where the prefix sum is one target, then two targets.

### Why the first chance is safe

Negative numbers and zeros can bring the sum back to the target later. In the example, the first cut could also go after the 4. Did we lose anything by cutting early? The picture below compares the two splits.

<figure data-figure="early-or-late"></figure>

The numbers between the two places add up to 0. So moving them into part 2 changes no sum. Any split with a later first cut can use the earliest one instead. The same holds for the second cut, because numbers that add up to 0 can move into part 3.

So if the walk finds fewer than two cuts, no split exists. The picture below shows that on `arr = [1, -1, 1, 2]`, the test `trap-two-hits`.

<figure data-figure="one-cut"></figure>

### Mistakes to watch for

**Not starting again from 0.** On `[1, -1, 1, 2]`, the sum from the very start is 1 at two places. Code that counts those two returns `true`, but the answer is `false`. The second cut belongs where the sum from the start is 2.

**Cutting after the last number.** On `[1, -1, 0]`, the test `trap-last-cut`, the target is 0. Cuts after the -1 and after the final 0 leave nothing for part 3. The answer is `false`.

With a target of 0, the walk can also find more than two cuts, as in `[0, 0, 0, 0, 0]`. That is fine. Keep the first two and let everything after them be part 3. This is why the code checks for at least two cuts, not exactly two.

### Cost

One pass finds the total and one pass finds the cuts, so this is O(n) time. We keep a few numbers, whatever the array's length, so it is O(1) extra space.
