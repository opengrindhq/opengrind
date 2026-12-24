## Scan the numbers put back

The set never ends, so you can't store it. You have to describe it with something small.

Start with pops alone. They return 1, 2, 3 and so on, so everything still in the set is one unbroken run. A counter, `next_free`, holds the first number of that run. That one number stands for all the rest.

Now a number is put back. If it is at or above `next_free`, it never left, and there is nothing to do. If it is below, it was taken out earlier. The counter can't describe it, so store it in a small set, `back`.

`pop_smallest` then has two places to look. Every number in `back` is below `next_free`, so `back` goes first. The simplest way to find its smallest number is to look at all of them.

The picture below runs one test, one call per step. Watch the two `add_back` calls that change nothing, and what the first pop after them looks at.

<figure data-figure="scan-waiting"></figure>

Say `b` is the most numbers waiting in `back` at once. A pop that scans them takes O(b) time, `add_back` takes O(1), and the space is O(b). With at most 1000 calls that is fast enough. With many more calls, the scan is the slow part.

## Min-heap of the numbers put back, plus a counter

We only ever want the smallest number in `back`, so there is no need to look at the others. A min-heap does exactly this job. It keeps its smallest item in front, and it adds an item or removes the smallest in O(log b).

A heap has one weakness here: it happily holds the same number twice. So keep a set beside it, `in_back`, with the numbers now waiting. `add_back` checks that set first.

The picture below runs the same calls. Watch the front of the heap when 1 is put back after 3, and watch `next_free` during the two pops that take from the heap.

<figure data-figure="smallest-in-front"></figure>

### Why it's correct

Every number in the set is in exactly one place: in the heap, or at `next_free` or beyond. **Everything in the heap is smaller than everything beyond it.** So the heap's front is the answer when there is one. When the heap is empty, the answer is `next_free`.

"Exactly one place" is what the checks in `add_back` protect. Skip the check for a waiting number, and it is stored twice. On `already-waiting-trap`, 3 then comes out twice in a row.

<figure data-figure="stored-twice-trap"></figure>

The check brings a trap of its own. When a number leaves the heap, it must leave `in_back` too. On `stale-mark-trap`, 1 keeps its old mark, so the next `add_back(1)` is ignored. The number 1 is lost.

<figure data-figure="old-mark-trap"></figure>

### Cost

Each call does at most one heap operation and one or two set operations. That is O(log b) time, and O(1) for a pop that uses the counter. The heap and the set each hold every waiting number once, so the space is O(b). The size of the numbers doesn't matter.
