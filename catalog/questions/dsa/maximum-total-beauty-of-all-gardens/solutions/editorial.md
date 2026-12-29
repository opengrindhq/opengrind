## Try every count of finished gardens

Two goals compete for the same flowers. One is to finish gardens. The other is to raise the lowest unfinished one. Spend too much on either and the score drops.

The plain way is to try every set of gardens to finish. But 100,000 gardens have far too many sets. We need to know which gardens to finish without trying them all.

### Which gardens to finish

Say we have settled how many to finish. Then finishing the largest ones never loses. The picture below shows why, on two gardens from the first example. Count the planted cells in each copy.

<figure data-figure="swap"></figure>

Finishing the small garden and leaving the large one can always be swapped. The large one gets finished, and the small one is lifted to where the large one stood. The flowers planted are the same, and so is the score.

So put the gardens in order. Only the number finished is left to try: none, the largest one, the largest two, and so on.

### Where the other flowers go

The flowers left over raise the **level**, the count in the lowest unfinished garden. To reach a level, every unfinished garden below it must be lifted to it. The level must stay below the target, because a garden at the target is finished.

The slow version raises the level by one flower at a time. Each time it adds up what every garden needs. It stops when the flowers run out. Watch the green cells grow while the orange ones shrink.

<figure data-figure="every-count"></figure>

The best score is in the middle. Finishing a third garden adds 3 points, but the level falls by 2 and that loses 4.

This is correct, but slow. There are `n` counts, up to `target` levels for each, and up to `n` gardens to add up at each level. That is O(n² × target) time, and O(n) space for the sorted copy.

## Finish the largest gardens, then search for the level

The count loop stays. What changes is how we find the level for each count.

A higher level never costs fewer flowers than a lower one. So if a level fits, every lower one fits too. If it doesn't, every higher one is out. One price settles all the levels on one side.

So try the middle of the levels still open, throw away one side, and repeat. This is **binary search**.

Pricing a level must be fast too. Keep **prefix sums**: for each `k`, the total flowers in the `k` smallest gardens. Say `cnt` unfinished gardens stand below level `mid`. Lifted, they hold `cnt × mid`. They hold `prefix[cnt]` now. The difference is the cost. A second binary search, on the sorted gardens, finds `cnt`.

The picture below finds the level for each count. The last column holds the levels: green ones fit, red ones don't, white ones are still open.

<figure data-figure="halve-levels"></figure>

It reaches the same levels as before: 5, 4, 4 and 2. So the scores are the same, and the best is 14 again. With a target of 100,000, each count needs about 17 tries instead of up to 100,000.

### Why finishing everything can lose

When every garden is finished, the second part of the score is 0. The next picture uses an example where the flowers can finish all three gardens. Compare the last two lines of its table.

<figure data-figure="cap"></figure>

That is why the code scores every count it can pay for, and doesn't just take the largest. It is also why the search ends at `target - 1`. Letting the level reach the target gives 20 here, but the answer is 18.

A garden may already be past the target, like the 8 here. The low counts then treat it as unfinished. That only scores them too low, and a later count scores it properly. If even the smallest garden is at the target, all are finished, and the answer is `n × full`.

### Why nothing is missed

Every count we can pay for is tried. For each, the swap says the largest gardens are a best choice, and the search finds the highest level the rest can reach. Once a count costs too much, larger counts cost at least as much, so the loop can stop.

### Cost

Sorting takes O(n log n). Then each of the `n + 1` counts searches up to `target` levels, and each try searches the sorted gardens once. That is O(n × log(target) × log(n)) time. The sorted copy and the prefix sums take O(n) space.
