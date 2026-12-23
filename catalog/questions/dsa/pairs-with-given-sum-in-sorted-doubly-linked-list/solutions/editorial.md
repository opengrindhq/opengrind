## Check every pair

We need every pair that adds up to `k`, and we don't know how many there are. So finding one pair is not enough.

The simplest way is to add every value to each value after it. When the sum is `k`, keep the pair.

The picture below runs this on a short list, `values = [1, 4, 5, 8]` with `k = 9`. The grid has a cell for every pair: the row is the smaller value, the column the larger one. A miss is crossed out and a match turns green.

<figure data-figure="every-pair"></figure>

It is correct, because no pair is skipped. Each pair is added once, smaller value first, so the pairs also come out in the right order.

But each sum settles only one cell. A list of 100,000 values has about 5 billion cells. That is O(n²) time, and O(1) space besides the output. It also never uses the fact that the list is sorted.

## Walk in from both ends

Add the smallest value and the largest one. In the first example, `values = [2, 3, 5, 6, 8, 11]` with `k = 11`, that is 2 + 11 = 13. It is too big.

The 11 was just added to the smallest value there is. Any other partner makes the sum bigger still. So 11 is in no pair, and one sum has ruled out its whole column of the grid.

The same works at the other end. When the sum is too small, the left value was added to the largest value still in play. Every other partner is smaller, so the left value can go.

A match finishes both values. No value repeats, so each one has exactly one partner that brings it to `k`, and they have found each other.

So keep a pointer at each end and add the two values:

1. If the sum is too small, move the left pointer to the next node.
2. If it is too big, move the right pointer to the node before it.
3. If it is `k`, keep the pair and move both.

Stop when the pointers meet or cross. In a doubly linked list, the right pointer steps back along the `prev` links. Here the values come as an array, so it is an index that goes down by one.

Watch the grid in the picture below. Each sum crosses out the rest of a row, the rest of a column, or both.

<figure data-figure="walk-in"></figure>

Moving two positions toward each other like this is called two pointers. Four sums settled all fifteen pairs.

### Why nothing is missed

A value is dropped only when it can't be in another pair with anything still in play. Its pairs with values dropped earlier were settled when those values went. So no pair is lost. The left pointer only moves to larger values, so the pairs come out ordered by their smaller value.

### Stop before the pointers meet

A pair needs two different nodes. If the loop also runs when both pointers stand on one node, that node is added to itself. The picture below shows this wrong version on the second example, `values = [2, 4, 6, 8, 10, 12]` with `k = 12`.

<figure data-figure="middle-alone"></figure>

So the loop runs only while left is before right. That also covers an empty list and a list of one node: the loop never starts, and the answer is empty.

### Cost

Each sum drops at least one value, so there are at most n - 1 sums. That is O(n) time. Only the two positions, their values and the sum are stored, so it is O(1) space besides the output.
