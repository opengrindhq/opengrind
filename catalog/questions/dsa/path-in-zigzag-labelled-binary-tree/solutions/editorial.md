## Walk up from the label, one row at a time

In most numbered trees, a node's parent is easy to work out. Here every second row runs backwards, so the label alone seems to say nothing about the parent.

We could write out every row down to the label, then look up each parent. For label 1,000,000 that means writing about a million labels, and the path has only 20. We want to go from a label to its parent directly.

### Give every spot a second number

First, suppose every row ran left to right. Call the number a spot would get then its **plain number**. The children of plain number `p` are `2p` and `2p + 1`. So the parent of any plain number is half of it, rounded down.

Labels don't follow that rule. Half of 10 is 5, but label 10 hangs under 6. So we need a way to swap a label for its plain number.

In an odd row, the two are the same. In an even row, one counts up while the other counts down. The picture below lines them up for row 4, one box at a time. Watch the sums.

<figure data-figure="mirror"></figure>

Every column adds up to 23, the row's first label plus its last. So in an even row, `plain = ends - label`, where `ends` is that sum. The same subtraction turns a plain number back into a label.

### Climb

Each step of the climb has three moves:

1. Swap the label for its plain number, if its row is even.
2. Halve it, rounding down. That is the parent's plain number.
3. Swap that back into a label, if the parent's row is even.

The picture below climbs from label 10. Find each spot in both trees: halving happens in the lower one, and the answer is read from the upper one.

<figure data-figure="climb"></figure>

The labels come out from the bottom up, 10, 6, 2, 1. Reverse them to get the path 1, 2, 6, 10.

The row number needs no search. Row `r` holds the labels with exactly `r` binary digits, so we count the digits. The row's ends are `2^(r-1)` and `2^r - 1`, which add up to `3 * 2^(r-1) - 1`.

### Why it's correct

Swapping never moves us in the tree. It only changes which number we use for the same spot. Halving moves up exactly one line, because in the plain tree it always gives the parent. So every label we collect belongs to the true parent of the one before, up to the root.

The usual mistake is to leave out the third move. The parent's plain number is then taken for its label. The picture below makes that mistake on label 6.

<figure data-figure="one-flip"></figure>

It returns 1, 3, 6, but the right path is 1, 2, 6. The slip hides on small inputs: labels 1, 2 and 3 still come out right. Every label from row 3 down comes out wrong.

### Cost

Each step climbs one row and does a fixed amount of arithmetic. A label `n` sits in row `log2(n) + 1`, rounded down, so there are O(log n) steps. That is O(log n) time, or 19 steps for the largest label allowed. The path holds one label for each row, so the space is O(log n) too.
