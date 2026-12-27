## Sort the window on every query

The numbers to leave out are defined by order, but the stream comes in no order. And the last `m` numbers change with every add.

The plain answer follows the statement. Keep the last `m` numbers in a queue, a list where numbers join at the back and leave at the front. On a query, sort a copy, drop `k` from each end and average the rest.

The picture below runs the first example, one call per step. Compare the two sorted copies.

<figure data-figure="sort-each-query"></figure>

It is correct, because each query does exactly what was asked. Between the two queries only one number changed, yet everything was sorted again. A query costs O(m log m) time, and the queue takes O(m) space. With 50,000 numbers in the window and 50,000 queries, that is over 2 billion numbers to copy and sort.

## Count and sum by value in a tree

The average doesn't need the order. It needs the sum of the middle numbers, and how many there are is always `m - 2k`.

That sum comes from a single kind of question: what do the `c` smallest numbers add up to? Ask it for `k`, and you have the low end. Ask it for `m - k`, and what is missing from the window's total is the high end. The picture below does this on the fourth example.

<figure data-figure="two-cuts"></figure>

### Blocks of values

To answer that question quickly, file the numbers by value. The values run from 1 to 100,000. For any stretch of values, we want to know how many of the window's numbers fall in it, and their sum.

One count per value would be slow to add up. So keep counts and sums for blocks of values. Block `i` ends at value `i`, and its length is the smallest power of two in `i`, which is `i & -i` in code. The picture below shows the blocks, then the ones an add changes and a read uses.

<figure data-figure="blocks"></figure>

This is a Fenwick tree, also called a binary indexed tree. An add steps from block to block, each time by the length of the block it is on. When a number leaves the window, the same steps take it out again.

The picture below runs the fourth example. Watch the last add: one number enters and the oldest one leaves.

<figure data-figure="fill-blocks"></figure>

### Finding the c smallest

Now walk up the values from 0. Try the widest block first, then halve the step each time. Take a block only if the count stays below `c`. In the picture below, green blocks are taken and crossed ones are refused.

<figure data-figure="find-smallest"></figure>

### Why it's correct

A refused block would bring the count to `c` or more. So the last number we need is inside it, and a smaller step looks there. A taken block leaves the count short, so everything in it belongs to the `c` smallest.

After the step of 1, the walk stands just before the value that reaches `c`. That value may appear many times, and only `c - count` copies are needed. In the fourth example the window holds two 3s, and the low end takes one. Taking every copy of the 3 at that point would return 3, but the answer is 4.

The number to take out of the tree is the oldest, not the newest. On calls that add 9, 9, 1, 1, 2 with `m = 4` and `k = 1`, taking out the newest returns 5, but the answer is 1.

### Cost

An add changes at most 17 blocks, because each step at least doubles the block's length. A removal is the same. A query makes two walks of 17 steps, from 65,536 down to 1. So each call is O(log V) time, where V is the largest value, 100,000. The window size no longer matters to the time.

The space is O(V + m), for the blocks and the queue. The Python version keeps only the blocks it has touched, in a map.
