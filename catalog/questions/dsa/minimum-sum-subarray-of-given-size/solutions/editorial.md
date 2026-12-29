## Add up every group

The smallest sum could sit anywhere in the array, so every group has to be compared. The hard part is doing that without adding the same values over and over.

The simplest method takes each starting position and adds up the `k` values from there. It keeps the smallest sum it has seen.

The picture below does this for the fourth example, with `k = 4`. The grid has one row for each group. Watch how much of it turns orange: those values were already added for an earlier group.

<figure data-figure="every-group"></figure>

This is correct, because no group is skipped. But there are `n - k + 1` groups, and each one costs `k` additions. That is O(n × k) time and O(1) space. With 100,000 values and `k = 50,000`, it is about 2.5 billion additions.

## Slide one group along with its sum

Put two neighbouring groups side by side. They share all but two values: the first of the old group and the last of the new one.

So we never need to add a group up again. When the group moves one place, add the value that enters and subtract the one that leaves. The shared values stay counted.

The picture below uses the same array. Watch the blue cells: after the first row, each group reads only one new value. The grey values are carried over in the sum.

<figure data-figure="slide"></figure>

The method is called a sliding window, here one of fixed size. The window is the group we are looking at.

### Why nothing is missed

The sum starts as the total of the first group. Each move makes the one change that turns that group into the next, so the sum is right at every step. The loop runs until the last value has entered, so every group is compared.

Negative values need no special care. One that enters lowers the sum, and one that leaves raises it. We can't stop early either, because a later group may always be smaller.

### Where it goes wrong

The loop is short, and most mistakes are at its two ends.

- **Stopping one step early.** The last group is never compared. The picture below shows it on the same array, and the test `min-last-window` catches it too.
- **Starting the smallest sum at 0.** In the test `increasing`, every group sums to more than 0. The code would return 0, a sum no group has. Start from the first group's sum.
- **A 32-bit sum.** In C++ and Java, 100,000 values of -100,000 add up to -10 billion, which doesn't fit in an `int`. Use a 64-bit type.

<figure data-figure="stops-early"></figure>

### Cost

The first group costs `k` additions. Each of the other `n - k` groups costs one addition and one subtraction. That is O(n) time, whatever `k` is. We keep only a few numbers, so the extra space is O(1).
