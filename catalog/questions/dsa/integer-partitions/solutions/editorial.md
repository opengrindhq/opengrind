## Build every order, then drop repeats

Splitting `n` into parts is easy. The hard part is listing each set of parts only once. A search adds one part at a time, so it builds parts in some order, and 1 + 1 + 2 has three orders.

The simplest search keeps the amount still left. It tries every part from 1 up to that amount, takes it away, and goes on with the rest. When nothing is left, the parts taken add up to `n`. To drop repeats, sort each finished list and keep it in a set.

The picture below splits 4 this way. Each box is what is left, and each line takes one part away. Watch the bottom row: a green slot is a new partition, and an orange one was already in the set.

<figure data-figure="orders"></figure>

It is correct. Every order of every partition is built, and the set drops the repeats. But eight paths gave only five partitions, and the gap grows fast. A number `n` has `2^(n - 1)` orders. For 18 that is 131,072 orders for 385 partitions.

Each finished list takes up to O(n log n) to sort, so the time is O(n · log n · 2^n). The set holds every partition, which is O(n · p(n)) space. Here p(n) is the number of partitions of `n`.

## Build parts in non-decreasing order

Any set of parts has exactly one order from small to large. So build only that order, and no partition can come out twice.

That takes one rule: the next part is never smaller than the last one. Each call gets the amount left and `smallest`, the last part taken. It tries only the parts from `smallest` up to the amount left.

The picture below splits 4 again, in the same tree. The brace shows which parts may come next. Watch the steps where a 1 would come after a 2 or a 3. That branch is crossed out, and it held a repeat every time.

<figure data-figure="in-order"></figure>

After each call returns, the code takes its part off the list and tries the next one. Take a part, go deeper, take it back: this is called backtracking.

### Why nothing is missed or repeated

Take any partition and sort its parts. Each part is at least as big as the one before, and it fits in what is left. So the search walks that path, and the partition is found. Every other order of those parts gets smaller somewhere, and the rule stops it there. So it is found once.

### Three near-misses

- Passing `part + 1` to the next call forbids repeats. For 4 it misses 2 + 2, 1 + 1 + 2 and four 1s.
- Starting every call from 1 brings the repeats back. For 4 it returns eight lists, not five.
- All calls share one list of parts. Saving it without a copy saves the same list each time, and it is empty at the end.

### Cost

Each call stands for one sorted list of parts that adds up to at most `n`. So the calls number p(0) + p(1) + … + p(n), which is at most (n + 1) · p(n). For 18 that is 1,597 calls, against 262,144 for the first search. Each pass of the loop makes one call, so the loops add nothing more. Copying a partition takes up to `n` steps, and there are p(n) of them. That makes O(n · p(n)) time in all.

The calls go at most `n` deep, and the shared list holds at most `n` parts. So the extra space is O(n), not counting the answer.
