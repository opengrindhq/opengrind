## One left-to-right run

You can map only one run of digits, and mapping may help one digit and hurt the next. The hard part is choosing where the run begins and where it ends.

### The brute force

Try every run, build the number it makes, and keep the largest. With 100,000 digits there are about 5 billion runs, and building each number takes up to 100,000 steps. That is O(n³) time, far too slow.

### Where the run begins

All the results have the same length. So the leftmost position where two of them differ decides which is larger, and nothing to the right can make up for it.

When you map a digit, it does one of three things. It grows, it stays the same, or it drops. Before the leftmost digit that grows, mapping can only lower the number or leave it as it is. So we skip those digits and begin the run at the leftmost one that grows.

### Where the run ends

From there we take in each next digit while it grows or stays the same. We end the run before a digit that would drop. The picture below does this on the second example, `4217`, where every digit maps to 3. Watch the red digits: one is skipped before the run, and the other ends it.

<figure data-figure="walk"></figure>

We never try another run, which saves all but one of those 5 billion. Taking the best choice at each digit, and never going back, is called a greedy choice.

### A digit that stays the same

The trap is a digit that maps to itself. It gains nothing, so it is tempting to end the run there. But the run can't have gaps, so ending it gives up every digit to the right. On `3501`, that returns `9501`. The picture below goes on and finds `9508`.

<figure data-figure="pause"></figure>

### Why not map every digit that grows?

Because those digits may not be side by side. In the picture below, every digit maps to 5, and the 9 in the middle of `4090` would drop.

<figure data-figure="gap"></figure>

### Why it's correct

Before the run, no digit can grow, so leaving them all alone is best. Inside the run, each digit becomes the larger of itself and the digit it maps to. No choice can do better at any of those positions.

Then comes a digit that would drop. Every position before it is already at its best, so taking it in loses right there. The run ends, and it can't begin again.

If the run reaches the last digit, it ends there. If no digit grows, the run never begins, and the number comes back unchanged. The third example shows this.

<figure data-figure="no-gain"></figure>

### Cost

The first loop checks each digit up to where the run begins, and the second goes on from there. Only the digit where the run begins is looked at twice. That is O(n) time. The list of digits and the result take O(n) space.
