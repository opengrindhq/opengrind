## Merge from every usable starting triplet

The order of the moves seems to matter, and there are far too many orders to try. So look at what one move can do.

A move keeps the larger number in each spot. So **a number never goes down**.

What if a triplet is above the target in one spot? Suppose we merge it anyway. The picture below merges the whole fourth example, top to bottom. Watch the second spot, where the target has 4.

<figure data-figure="overshoot"></figure>

One 7 spoils the merged triplet for good. So a triplet above the target in any spot can never be used, even when its other numbers look right. Call the rest the **usable** triplets: at or below the target in all three spots.

With the bad ones gone, no move can do harm. The simplest plan is to take each usable triplet as a start and merge every usable triplet into it. If one of the results is the target, the answer is true.

The picture below does that. Each cell of the square is one merge.

<figure data-figure="every-start"></figure>

It is correct, but look at the end of each row of the square. Every start finishes on the same three numbers. With `n` usable triplets that is `n × n` merges, so O(n²) time, and O(n) space for the usable list. For 100,000 triplets it can mean 10 billion merges.

## Keep the usable triplets and take their largest values

Every start ends the same way because each spot just collects the largest number it meets. So the start doesn't matter, and neither does the order. We need only three numbers: **the largest usable number in each spot**.

One pass finds them. For each triplet, first ask whether it is above the target anywhere. If it is, skip it. If not, let it raise the largest numbers. At the end, compare the three with the target.

In the picture below, a row is crossed out when it can't be used. Green shows a number that raised a largest value.

<figure data-figure="one-pass"></figure>

Deciding on each triplet at once, and never going back, makes this a **greedy** solution.

### Why it is correct

If the three largest numbers equal the target, we can build it: merge every usable triplet into one of them. If they don't, some spot is still too small. Only an unusable triplet could raise it, and merging it would push at least one spot past the target for good.

The second example shows that case. For `[[2, 5, 3], [4, 9, 2]]` and target `[4, 5, 3]`, the only 4 comes with a 9. That triplet is skipped, the largest numbers are 2, 5 and 3, and the answer is false.

Two shortcuts go wrong:

- **Checking each spot alone.** For `[[2, 9, 1], [1, 3, 4]]` and target `[2, 3, 4]`, every target number appears in its own spot. But the 2 comes with a 9, so the answer is false.
- **Skipping the check for big triplets.** For `[[3, 1, 1], [1, 4, 1], [1, 1, 5], [6, 1, 1]]` and target `[3, 4, 5]`, the 6 spoils the first spot. Without that triplet the answer is true.

### Cost

Each triplet takes at most three checks and three comparisons, so this is O(n) time. We store three numbers, whatever the length of the list, so it is O(1) space.
