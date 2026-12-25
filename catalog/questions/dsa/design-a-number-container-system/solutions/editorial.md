## Scan every filled index on each find

Many indices can hold the same number, and any `change` can take one of them away. So the smallest index for a number keeps moving.

The simplest answer is to look again each time. Keep the number each index holds now. A `change` overwrites one number. A `find` reads every filled index and keeps the smallest one that holds the number.

The picture below runs the fourth example. Watch the brace: it marks the indices each `find` reads.

<figure data-figure="scan"></figure>

It is correct, because it looks at every index that could be the answer. A `change` takes O(1) time. A `find` takes O(n), where `n` is the number of filled indices. With 50,000 filled indices and 50,000 finds, that is 2.5 billion reads. Space is O(n).

## A min-heap of indices for each number, cleaned up on find

A `find` wants one index: the smallest for its number. So it is tempting to keep only that one. The picture below tries it on the test `trap-replace-keeps-second`.

<figure data-figure="kept-smallest"></figure>

When the smallest index moves away, the next smallest must take over. So each number has to remember all its indices, with the smallest one ready. A min-heap does that. It always has its smallest item in front, and adding an item or removing the front one takes O(log size) time.

Keep two things: the number each index holds now, and a heap of indices for each number. A `change` writes the number and adds the index to that number's heap.

The index may also have an entry in its old number's heap. That entry is now stale: it says something that is no longer true. It could be anywhere in the heap, and finding it would take a search.

So leave it there. A stale entry can give a wrong answer only from the front, and the front is where it is cheap to remove. **On a `find`, check what the front index holds now, and drop it if that is another number.** Repeat until the two agree or the heap is empty. Leaving old entries until they reach the front is called lazy deletion.

The picture below shows each of those checks on the fourth example.

<figure data-figure="front-check"></figure>

And here is the whole test, one call at a time. The stale 8 waits in the heap for 3 through two finds, and goes when it reaches the front.

<figure data-figure="whole-test"></figure>

### Why it's correct

Every `change` adds an entry, so each index always has an entry in the heap of the number it holds now. We drop an entry only when its index holds another number. So a good entry is never lost.

When the front index agrees, it is the answer. Every other index holding the number is in the same heap, and none of them is smaller.

Skipping the check breaks this. In the test `trap-replace-hides-old`, index 4 changes from 7 to 9. Without the check, `find(7)` still returns 4, but the answer is -1.

### Cost

Let `c` be the number of `change` calls. Each one adds one entry, in O(log c) time.

One `find` may drop many entries. But a dropped entry never comes back, so all the finds together drop at most `c`. That makes a call O(log c) amortized, meaning averaged over all the calls.

Space is O(c), because stale entries stay until a `find` meets them.
