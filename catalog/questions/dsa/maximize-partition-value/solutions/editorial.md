## Try every split

One part is easy to value. The hard part is where to cut. Moving one cut changes the part on each side of it, so a cut can't be judged alone.

The simplest way is to try them all. To make `k` parts, place `k - 1` cuts in the gaps between numbers. Value each part, add the values up, and keep the largest total.

The picture below does this for `nums = [5, 2, 7, 1]` and `k = 2`. There is one cut to place and three places for it.

<figure data-figure="every-cut"></figure>

It is correct, because no split is skipped. But 100 numbers in 50 parts can be cut in about 5 × 10^28 ways. Each one also takes O(n) steps to value. The space is O(n) for the cuts and the parts.

Most of that work is repeated. Many splits end with the same last part, and differ only in how the numbers before it are cut.

## Best split of each prefix

Look only at the last part. Once we fix where it starts, its value is fixed too. The numbers before it still need the best split into one part fewer. That is the same question on a shorter list, so we can answer it once and save it.

The first few numbers of a list are called a prefix. So we keep one saved total for each prefix and each number of parts. To fill one, try every start for the last part:

`saved total before the last part + value of the last part`

The largest of these sums is the one to save.

The last part is cheap to value if its start walks backwards. Each step adds one number to the part. Add it to the sum, and update the smallest and the largest. Nothing is scanned again.

The picture below runs this on the same list. The upper row has the totals for one part fewer. Watch the last three steps, which fill the final box. The last part grows from `[1]` to `[7, 1]` to `[2, 7, 1]`, and the middle one wins.

<figure data-figure="last-part"></figure>

Saving answers for shorter lists and building longer ones from them is called dynamic programming.

### Why nothing is missed

Take any split of a prefix. Its last part starts somewhere, and we tried that start. The numbers before it can't total more than the amount we saved for them. So no split beats the one we keep.

Some boxes have no answer, such as two parts from one number. They need a mark that no real total can equal. Zero won't do. In the test `one-part-negative`, the answer is -12, and a box that starts at 0 would never go down to it.

### Cost

There are `k` rows with up to `n` boxes, and each box tries up to `n` starts. Each try takes constant work, so the time is O(k · n²). That is at most about 500,000 tries for 100 numbers. Each row reads only the row before it, so two rows are enough, and the space is O(n).

### A faster way

The sums of the parts always add up to the sum of the whole list. So a split only decides the gaps between each part's largest and smallest number.

That gap is the biggest difference between any two numbers in the part. So we can walk the list once and choose, in each part, one number to add and one to subtract. For each number of parts, remember four totals: nothing chosen yet, one added, one subtracted, or both done. That takes O(k · n) time. The limits here don't need it.
