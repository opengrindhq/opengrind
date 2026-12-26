## Re-sort after every operation

The rule leaves no choice: always combine the two smallest numbers. The new number is larger than both, so the smallest number in the list never goes down. We just repeat until it reaches `k`, and count.

The hard part is that each operation changes the list. The two smallest numbers now may not be the two smallest a moment later.

The simplest way is to keep the list sorted. Take the first two numbers, add the new one, and sort again. In the picture below, watch where the blue number lands after each sort.

<figure data-figure="sort-again"></figure>

It lands at the front, then in the middle, then at the end. So we can't skip the sort and leave each new number at the back. The next picture shows a version that tries.

<figure data-figure="sort-once"></figure>

It returns 4, but the answer is 3. On `nums = [1, 2, 100, 100]` with `k = 50` it goes wrong the other way. It sees 100 at the front and stops after one operation, while a 4 still waits at the back.

### Cost

Each operation removes two numbers and adds one, so the list gets one shorter. That allows at most `n - 1` operations.

Sorting costs O(n log n), and it runs once for each of the `m` operations. That is O(m × n log n) time. With 200,000 numbers and nearly as many operations, it is far too slow. The list takes O(n) space.

## Keep the numbers in a min-heap

Sorting puts every number in order, but an operation only uses the two smallest. The order of the rest doesn't matter yet. So we need something that hands over the smallest number and takes in a new one, both quickly.

A **min-heap**, also called a priority queue, does this. Picture it as a tree where no number is larger than the numbers under it. The smallest is then always on top.

1. Put every number in the heap.
2. While the top is below `k`, take the top out as `x`, then take the new top out as `y`.
3. Put `2 * x + y` back, and count one operation.

The picture below runs the same example. Watch the top: the first new number goes straight there, and the next two wait below.

<figure data-figure="heap-steps"></figure>

### Why it's correct

Taking the top twice always gives the two smallest numbers, so each step is exactly the operation in the question. A new number goes back into the same heap, so it is found again as soon as it is among the smallest.

We stop when the top is at least `k`. Nothing in the heap is smaller than the top, so every number has reached `k`. One operation earlier, the top was still too small, so no smaller count works.

### Where it goes wrong

- **Combining a number equal to `k`.** The loop runs while the top is below `k`, not at most `k`. On `nums = [5, 5]` with `k = 5` the answer is 0, but `<=` gives 1.
- **32-bit integers.** On `nums = [999999999, 1000000000]` with `k = 1000000000`, the new number is 2,999,999,998. That doesn't fit in 32 bits, so use 64-bit integers.

### Cost

Taking out or putting back a number moves it along one path of the tree, which costs O(log n). Each operation does that three times, and there are at most `n - 1` operations. That is O(n log n) time, and the heap takes O(n) space.
