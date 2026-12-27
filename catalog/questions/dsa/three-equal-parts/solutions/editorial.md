## Try every pair of cuts

Three parts must read the same number, but we don't know where any of them ends. Moving one cut changes two parts at once.

The simplest way is to try every pair of cuts. Read the three parts as binary numbers and compare them. Return the first pair where all three are equal.

The picture below walks the first example. The grid has a cell for every pair of cuts: the row is `i`, the end of the first part, and the column is `j`, the start of the third. Each step tries one row, and the last one stops at the pair that works.

<figure data-figure="every-cut"></figure>

It is correct, because no pair is skipped. But a list of 30,000 digits has about 450 million pairs, and each pair reads the whole list again. That is O(n³) time. The numbers we read take O(n) space.

## Match the last part against the ones

Zeros in front of a part are free: `0011` and `11` read the same. The ones are not free. Equal binary numbers have the same number of ones, so each part must hold exactly a third of them.

That tells us more than it seems to. A cut can't reorder the list, so the first third of the ones belongs to the first part, the next third to the second, and the rest to the third. If the ones don't divide by three, the answer is `[-1, -1]`.

The last part tells us the rest, because it must run to the end of the list. So from its first 1, we already know every digit it reads. The picture below finds that pattern on the fourth example.

<figure data-figure="anchors"></figure>

Now the other two parts must read the same pattern from their own first ones. The picture below writes the pattern under the list twice and checks both copies, digit by digit.

<figure data-figure="match"></figure>

Both copies match, so a cut exists. Watch where the spare zeros go. One more zero at the end of a part would double its number. In front of the next part it changes nothing. So each cut goes right after a copy.

<figure data-figure="cut-places"></figure>

The parts have 3, 5 and 4 digits, and all of them read 6.

### Why nothing is missed

We never chose anything. The count of ones decides which ones each part gets. The end of the list decides the pattern. So if either copy fails to match, no other cut can help.

Counting the ones is not enough by itself. The picture below runs the same code on `[1, 1, 1, 0]`. Each part gets one 1, but the last part reads 2 and the others can only read 1.

<figure data-figure="no-fit"></figure>

One list has no first ones at all: all zeros. Every part then reads zero, so any cut works, and the code returns `[0, 2]`.

### Cost

One pass finds the ones. The pattern has at most `n` digits, and we check each against two others. That is O(n) time. The list of positions of the ones takes O(n) space.
