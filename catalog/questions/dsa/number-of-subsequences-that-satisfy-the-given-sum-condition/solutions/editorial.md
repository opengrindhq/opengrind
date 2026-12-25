## Try every subsequence

A subsequence can hold many numbers, but only its smallest and largest decide whether it is good. We call each choice of positions a group.

The simplest way is to build every group, add its smallest to its largest, and compare the sum with the target. The picture below does this for the first example. Compare the last column with the column for 1 and 4: the 2 between them changes nothing.

<figure data-figure="every-group"></figure>

This is correct, because no group is skipped. But `n` numbers make 2ⁿ − 1 groups, and 30 numbers already make over a billion. Reading each group costs up to `n` more, so it takes O(n · 2ⁿ) time. It needs O(n) space for the group being checked.

## Try every smallest and largest pair

Many groups share the same two ends, so we can count them together. The order of the list doesn't matter for a smallest or a largest, so sort it first.

Now choose a smallest number at position `i` and a largest at a later position `j`. Each number between them can be in or out. That is two choices for each, so `2^(j - i - 1)` groups have exactly these ends. A number alone is one group.

The picture below fills one cell for each pair of ends in the last example. When a sum goes over the target, the rest of that row goes over too.

<figure data-figure="every-ends"></figure>

Every group has one smallest position and one largest, so it is counted in one cell. The powers of two are worked out once and stored, which takes O(n) space. There can still be about `n²/2` pairs, so this takes O(n²) time. For 100,000 numbers that is 5 billion.

## Move two pointers inward

Look at one row of that grid. If the smallest is 2 and the largest may go up to 7, the cells hold 1, 1, 2 and 4. They add up to 8, which is 2³. The reason is simple: keep the 2, and each of the three later numbers is in or out.

So we don't need the cells one by one. We only need how far each row reaches. Put one marker on each end of the sorted list and add the two numbers:

- **The sum fits.** Add `2^(right - left)`, the rest of the row, and move `left` on.
- **The sum is over.** The number at `right` is too big even with the smallest number left. Move `right` back.

This is the two pointers technique. In the picture below, watch each sum settle a run of cells: a row turns green, or a column is crossed out.

<figure data-figure="close-in"></figure>

### Why nothing is missed

A number leaves from the right only when it goes over with every number still there. A number leaves from the left only when all the good groups it starts have been counted. So each good group is counted once, at its first position in the sorted list. Equal numbers are covered too, since each has its own position.

Sorting is what makes both moves safe. Run the same loop on the last example as given, `[7, 3, 8, 4, 2]`. The ends 7 and 2 fit, so it counts every group with the 7, even those holding the 8. It returns 24, but the answer is 11.

The count grows fast, so reduce it modulo `10^9 + 7` at every addition.

### Cost

Each step moves one of the pointers, so the walk takes at most `n` steps. Sorting costs more, so the total is O(n log n) time. The sorted copy and the stored powers take O(n) space.
