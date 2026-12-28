## Rescan for the biggest number

One operation takes away half of one number. We want as few operations as possible, so each one should take away as much as it can. The hard part is that the best number to halve keeps changing.

The biggest number has the biggest half, so halve that one. What is left of it goes back in the list. Then look again, because the biggest number may be a different one now, or still the same one.

Keep a running total of what has been removed. Stop when it reaches the goal, half of the starting sum.

The picture below runs this on the fourth example, `nums = [9, 2, 20, 6, 8]`. Watch the last column: the halves removed never grow from top to bottom.

<figure data-figure="biggest-each-time"></figure>

### Why it's correct

Could a smaller half now lead to bigger ones later? No. Halving a number only makes its next half smaller.

So every half still waiting is no bigger than one on offer now. We always take the biggest on offer. After `k` operations, we hold the `k` biggest halves there are, and no other `k` operations can remove more. If three of ours fall short of the goal, any three do.

This is a **greedy** method: the best choice now is also part of the best plan.

### Where it goes wrong

**Halving each number only once.** It is tempting to sort the numbers and go through them a single time. But what is left of a big number can still be the biggest. The picture below runs this on the same list, and it needs 5 operations instead of 4.

<figure data-figure="once-each"></figure>

**Losing the fractions.** Half of 9 is 4.5, not 4. With integer division, `nums = [1]` removes 0 each time and never reaches its goal of 0.5. Use floating-point numbers.

**Moving the goal.** The goal is half of the starting sum. Work it out once, before the loop.

### Cost

Each operation reads all `n` numbers, so `k` operations take O(n · k) time. Halving every number once removes exactly half of the sum, so `k` is never more than `n`. With 100,000 equal numbers, `k` is 100,000, and that is 10 billion reads. The copy of the list takes O(n) space.

## Halve the biggest number, kept in a heap

One operation changes one number, yet the scan reads all of them again. We only ever need to know which number is the biggest now.

A **max-heap**, one kind of priority queue, answers that without a scan. It keeps its biggest item in front. Taking that item out or putting a new one in costs O(log n).

1. Put every number in the heap.
2. Take the front number and halve it.
3. Add one half to the total removed, and put the other half back.
4. Repeat until the total reaches the goal.

In the picture below, orange is the number being halved, and green is the half that goes back. Watch where the green one lands.

<figure data-figure="biggest-in-front"></figure>

### Why it's correct

Every half goes back before the next operation, so the heap always holds the current values. Its front is the same number the scan would find. If two numbers tie, either one is fine, because their halves are equal.

### Where it goes wrong

**Using a min-heap.** Python's `heapq` puts the smallest item in front, and so does Java's `PriorityQueue`. In Java, give it the reverse order. The Python code stores each number as `(-x, x)`, so the biggest number has the lowest first value and comes out first.

### Cost

Filling the heap takes at most O(n log n) time. Each of the `k` operations costs O(log n), and `k` is at most `n`. The total is O(n log n) time, and the heap takes O(n) space.
