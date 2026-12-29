## Try every split point

It is tempting to fill each row as full as it will go. But a full row scores one point, the same as a row that leaves `m` places. Taking one word too many can ruin the next row.

The picture below fills the rows of the fourth example greedily. Watch the second row.

<figure data-figure="fill-up"></figure>

So where should a row end? We can't tell by looking at that row alone. Look at the last row instead.

Once we fix the word it starts at, the words before it are a smaller version of the same question. Keep a box for each word: the best score of all the words before it. Then for a last row that starts at word `start`:

`score = box[start] + 1` or `box[start] - 1`

Try every start that fits, and keep the largest. Building each answer from saved smaller ones is called dynamic programming.

The picture below fills the boxes for the first example. The grid keeps every row tried.

<figure data-figure="last-row"></figure>

Nothing is missed, because every last row that fits is tried on a box already at its best.

The boxes take O(n) space. The trouble is time. With 100,000 words of length 1 and `k = 10,000`, about 5,000 starts fit for each last word. That is roughly 500 million tries, and O(n²) in the worst case.

## Best start in a sliding window

Call a row **snug** if it leaves at most `m` places, and **loose** if it leaves more. A snug row gains a point and a loose one loses a point.

Now fix where a row starts and keep adding words. It only gets wider. So it goes from loose to snug to too wide, and never back.

The picture below shows this for every start of the fourth example. Follow one column down, then watch the two coloured bands.

<figure data-figure="turning"></figure>

For each last word, the starts that fit form one stretch, snug on the left and loose on the right. All we need is the highest box in each part.

Both parts only slide right. That makes each one a sliding window maximum: the largest value in a range that moves forward.

**Take two starts in the same part. If the later one's box is at least as high, the earlier one is no longer needed there.** The later start makes a shorter row, so it stays in that part at least as long.

So keep each part as a line of starts. Before a new start joins at the back, drop every start there whose box is no higher. The boxes left go down from front to back, so the front is always the highest. A line open at both ends like this is a monotonic deque.

The picture below fills the same boxes. At each box it reads only the two fronts.

<figure data-figure="two-lines"></figure>

### Why nothing is missed

A start leaves the front only when it no longer belongs in that part. It leaves the back only when a later start does at least as well for as long. So the highest box of each part is always at its front.

The two lines are separate. Start 3 is dropped from the loose line, because start 4 is as good and stays loose longer. But start 3 turns snug first, and it gives the answer. If only the starts still in the loose line move across, the fourth example returns 0, not 2.

A start that is too wide must go at once. On `lengths = [1, 2, 3, 4, 5, 6]` with `k = 12` and `m = 2`, keeping it returns 2, but the answer is 1.

### Cost

To find a row's width in one step, store running totals of the lengths, counting one blank with each word. The width is the difference of two totals, minus the one blank too many.

One box may drop many starts. But each start joins each line once and leaves it at most once. That is O(n) time in all. The totals, the boxes and the two lines take O(n) space.
