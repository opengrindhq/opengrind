## Rescan for the largest each step

Every operation makes one element smaller, so the best element to halve keeps changing. We have only `k` operations, and each one should take as much off the sum as it can.

Halving 28 leaves 14, so it saves 14. Halving 9 leaves 4, so it saves 5. A larger element never saves less than a smaller one. So halve the largest, then look again.

The simplest way reads the whole array before each operation. The picture below runs this on the fourth example, `nums = [9, 28, 2, 12, 5]` with `k = 5`. Watch the last column: the savings never grow from top to bottom.

<figure data-figure="rescan"></figure>

### Why it's correct

Taking the best saving now could, in theory, spoil a later choice. To see that it can't, list every saving there is. Halve each element until it is 0, and write down what each halving saves.

<figure data-figure="savings"></figure>

Two facts make this work. A row adds up to its element, so whatever we don't take is exactly the sum that is left. And a row never rises, because an element only gets smaller.

So any saving not yet on offer waits behind one at least as large. Taking the largest on offer `k` times collects the `k` largest savings of all, and no plan can take more. This is a **greedy** method: the best choice now is also part of the best plan.

### Where it goes wrong

**Halving each element only once.** It is tempting to sort the array once and halve the first `k` elements. But a halved element can still be the largest. On the same array, this version ends with 27 instead of 20.

<figure data-figure="halve-once"></figure>

### Cost

Each operation reads all `n` elements, so the time is O(n · k). With 100,000 elements and 100,000 operations, that is 10 billion reads, which is too slow. The copy of the array takes O(n) space.

## Greedy with a max-heap

One operation changes one element, yet the scan reads all of them again. We only ever ask one question: which element is the largest now?

A **max-heap**, one kind of priority queue, answers that without a scan. It keeps its largest item in front. Taking that item out, or putting a new one in, costs O(log n).

1. Put every element in the heap.
2. Take the front element out and put its half back.
3. After `k` operations, add up the heap.

In the picture below, orange is the element taken out, and blue is the half that goes back. Watch the bottom row: it collects the five green savings from the grid above, in order.

<figure data-figure="heap-walk"></figure>

### Why it's correct

The half goes back before the next operation, so the heap always holds the current values. Its front is the largest element, the same choice the scan makes. If two elements tie, either is fine, because they save the same.

There may be more operations than we can use. When the front is 0, every element is 0, so we can stop.

<figure data-figure="nothing-left"></figure>

### Where it goes wrong

**Using a min-heap.** Java's `PriorityQueue` puts the smallest item in front, so give it the reverse order. Python's `heapq` does the same, so the code here stores each element as `(-x, x)`. The largest element has the lowest first number, so it comes out first.

**Adding up in 32 bits.** The sum can reach 10^14, so C++ and Java need a 64-bit total.

### Cost

Building the heap takes O(n) time in Python and C++. Each of the `k` operations takes one element out and puts one in, for O(log n). The total is O(n + k log n) time, and the heap takes O(n) space. The Java and JavaScript versions add the elements one by one, which costs at most O(n log n) and is still fast.
