## Count the values in the window on every query

One window is easy to answer. The hard part is that there are 10,000 of them over the same list, and each may cover most of it.

The direct way is to read the window and count each value. If a count reaches the threshold, that value is the answer. The picture below answers the first example this way. Watch how often the same columns turn blue.

<figure data-figure="count-again"></figure>

It is correct, because every value in the window is counted. But a window can hold 20,000 values, so 10,000 queries take up to 200 million steps. That is O(n) time per query. The counts take O(n) space at worst.

Counts are also awkward to prepare ahead. A stretch of the list may hold thousands of different values, so its full counts are as long as the stretch itself. We need something shorter to keep.

## Segment tree of candidates, then count with sorted positions

The threshold is more than half of the window. That lets us forget almost every count.

Cross out two different values together, and repeat until no two different values are left. A value that fills more than half can't disappear, because it has more copies than all the others together. So a stretch shrinks to one value and its number of extra copies.

The picture below does this to each half of the fourth example's list, then to what the halves have left.

<figure data-figure="pair-off"></figure>

This is the Boyer-Moore majority vote, done in pieces. What is left is called the candidate. If any value fills more than half, it is the candidate. The reverse isn't true, so we still have to count it.

### Build the tree

Two neighbouring stretches join in one step. Equal values add their extra copies. Different values cancel one for one, and the larger side keeps the rest.

So cut the list in half again and again, down to single values. Every stretch becomes a node that joins its two children. This is a segment tree. The picture below fills it from the bottom up.

<figure data-figure="build"></figure>

### Find the candidate for a window

A window is covered exactly by a few nodes. Start at its two ends in the bottom row and climb. When a node's parent would reach outside the window, take the node itself.

The picture below answers both windows of the fourth example. Watch the box at the bottom, which holds what is carried.

<figure data-figure="window"></figure>

The code takes nodes from both ends, not from left to right. That is fine, because crossing out pairs of different values works in any order.

### Count it

Keep a sorted list of positions for each value. Two binary searches in the candidate's list find where the window begins and ends. The gap between them is the count.

<figure data-figure="settle"></figure>

### Why it's correct

The nodes taken cover each position of the window once. All the crossing out, inside nodes and between them, removes pairs of different values from that window. So a value that reaches the threshold survives as the candidate. The count then checks it exactly.

Skipping the count is the usual slip. On `[5, 6, 7, 8]` with a threshold of 3, the pairs all cancel, yet the node still has 7 written in it. Returning it is wrong; the answer is -1.

Comparing the extra copies with the threshold is wrong too. In the first example, 4 appears three times in the window 0 to 3, but it has only 2 extra copies there.

### Cost

The tree has fewer than 4n nodes and each is filled once. The position lists hold n numbers in all. So building takes O(n) time and O(n) space.

A query takes at most two nodes on each level. For 20,000 values, that is about 30 nodes. Each of the two searches takes about 15 steps. So a query costs O(log n) time, whatever the size of the window.
