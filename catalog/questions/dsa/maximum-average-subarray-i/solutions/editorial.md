## Add up every block

Any block could hold the highest average, so we have to compare them all. The hard part is doing that without adding the same numbers many times.

One thing gets simpler first. Every block has exactly `k` numbers, so every total is divided by the same `k`. The block with the highest total also has the highest average. We can compare totals, which are integers, and divide once at the end.

The simplest method takes each starting position and adds up the `k` numbers from there. The picture below does this for the fourth example, with `k = 4`. The grid has one row for each block. Watch how much of it turns orange: those numbers were already added for an earlier block.

<figure data-figure="every-block"></figure>

This is correct, because no block is skipped. But there are `n - k + 1` blocks, and each one costs `k` additions. That is O(n × k) time and O(1) space. With 100,000 numbers and `k = 50,000`, it is about 2.5 billion additions.

## Slide one block along with a running total

Put two neighbouring blocks side by side. They share all but two numbers: the first of the old block, and the last of the new one. So when the block moves one place, one number enters and one leaves.

That means we never need to add a block up again. Keep its total, add the number that enters, and take off the number that leaves. The shared numbers stay counted.

The picture below uses the same list. Watch the green cells: after the first row, each block reads only one new number. The grey numbers are carried over in the total.

<figure data-figure="slide"></figure>

The total is right at every step. It starts as the sum of the first block, and each move makes the one change that turns that block into the next. The loop runs until the last number of the list has entered, so every block is compared.

This method is called a sliding window, here one of fixed size. The window is the block we are looking at.

Three mistakes are common:

- **Nothing leaves.** If we only add, the total soon covers more than `k` numbers. The picture below shows it on the same list. The test `grows-trap` catches it too.
- **Stopping one place early.** The last block is never compared. In `best-at-end-trap`, `[1, 2, 9]` with `k = 2`, the last block is the best one.
- **Starting the best total at 0.** In `all-negative` every block sums to less than 0, so 0 would win, and no block has that total. Start from the first block's total instead.

<figure data-figure="never-drops"></figure>

The first block costs `k` additions. Each of the other `n - k` blocks costs one addition and one subtraction. That is O(n) time, whatever `k` is. We keep only two totals, so the extra space is O(1).
