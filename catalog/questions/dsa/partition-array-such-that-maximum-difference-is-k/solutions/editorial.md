## Sort, then group from the smallest number

Any mix of numbers could form a group, so it is hard to see which ones belong together.

The direct way is to try every split into groups. Ten numbers already have more than 100,000 splits, and the list can hold 100,000 numbers. We need a rule that picks each group without trying the others.

Start with the smallest number of all. It has to be in some group, and nothing there can be below it. So its group can hold any number up to `k` above it, and nothing higher.

The picture below shows this on the third example, `nums = [20, 5, 13, 6, 14, 30]` with `k = 8`.

<figure data-figure="reach"></figure>

Taking every number in reach costs nothing. Each one needs a group anyway, and pulling it out of another group never makes that group wider. Then ask the same question about the smallest number left, and repeat.

Finding the smallest number left again and again would be slow. Sort a copy of the numbers once instead. Then each group is a run of neighbours, and its first number is its smallest.

For each number, from smallest to largest:

1. Work out its gap from the first number of the open group.
2. If the gap is at most `k`, it joins that group.
3. If not, count a new group and let this number open it.

The next picture runs this. Watch the grey stretch, the reach of the open group. It moves only when a number falls outside it.

<figure data-figure="walk"></figure>

Taking as much as fits now, and never going back, is called a **greedy** algorithm.

### What about the original order?

It never matters. A group is judged only by its largest and smallest numbers, and it can take numbers from anywhere in the list. In the picture, the orange group is 20 and 14, which have three other numbers between them in the top row. We sort only to decide who goes together.

### Why no split does better

Look at the numbers that opened the groups: 5, 14 and 30. Each is more than `k` above the one before it, so any two of them are more than `k` apart. No two can share a group, so every split needs at least that many groups. We used exactly that many.

### The traps

**Measuring from the number before.** Many small gaps can add up to a wide group. The picture below makes this mistake on the same numbers.

<figure data-figure="small-gaps"></figure>

**Skipping the sort.** In the order given, 20 opens the first group. Then 5 - 20 is negative, which is never more than `k`, so 5 joins a group it is 15 away from. That version returns 2, and the answer is 3.

**Refusing a gap equal to `k`.** The limit is "at most `k`". With `k = 0`, equal numbers still share a group, as the two 10s do in the second example.

### Cost

Sorting takes O(n log n) time. The walk after it does constant work for each number, O(n). The total is O(n log n) time. The sorted copy takes O(n) space.
