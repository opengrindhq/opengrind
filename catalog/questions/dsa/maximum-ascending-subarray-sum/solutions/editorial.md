## Add up every stretch

A rising stretch is easy to spot. What we don't know is which one has the largest total: a short one of large values can beat a long one of small values.

The simplest way is to try them all. For each start and each end, check that every value is greater than the one before it. If so, add the values up, and keep the largest total.

The picture below does this on `[4, 9, 2, 6]`. Each cell of the grid is one stretch: its row is the start and its column the end.

<figure data-figure="every-stretch"></figure>

It is correct, because no stretch is skipped. But the same values are checked and added again and again. If 100 values all rise, that is about 170,000 comparisons and as many additions. The time is O(n³). The space is O(1), though the Python version copies each stretch to add it up.

With at most 100 values this still passes. We can do far less work, though.

## Carry one running total

Look at which stretches we never needed to add up. There are two kinds.

- **It holds a break.** When a value is not greater than the one before it, no rising stretch can hold both. So every stretch that started earlier ends here.
- **It starts partway through a rise.** Put the value before it in front, and it still rises. Every value is positive, so the total grows. The shorter stretch can't win.

That leaves one stretch for each end: the one that starts right after the last break. Its total comes from the total just before. If the new value is greater than the one before it, add it. If not, a new stretch starts at this value, and the total is the value alone.

The picture below reads the same list. Watch the grid: each step fills in one cell and crosses out the stretches it rules out.

<figure data-figure="one-total"></figure>

In the code, `current` is the total of the open stretch, and `best` is the largest `current` so far. Reading the list once like this is called a single pass, or a linear scan.

### Why nothing is missed

The best stretch ends at some value. When we read that value, `current` holds the largest total that ends there, and we compare it with `best` right away. So it counts even when it ends at the last value.

A break changes `current`, never `best`. In the picture, the 13 is kept after the 2 starts a new stretch.

`current` and `best` both begin at the first value. So a list with one value needs no step at all: `[5]` gives 5.

### The traps

**Letting equal values join.** The rule is strictly greater, so `>=` is wrong. The picture below shows it return 40 when the answer is 30.

<figure data-figure="wrong-equal"></figure>

**Starting the new total at 0.** The value that breaks a stretch is the first value of the next one. On `[3, 1, 2, 9]`, setting the total to 0 loses the 1. That gives 11, but the answer is 12.

**Keeping the longest stretch.** The question asks for the largest total, not the most values. The picture below has a stretch of four values and one of six. Watch the kept total fall.

<figure data-figure="wrong-longest"></figure>

### Cost

Each value is compared with the one before it and added at most once, so the time is O(n). For 100 values that is 99 comparisons with a neighbour. Only a few numbers are kept, so the space is O(1).
