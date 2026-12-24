## Sort the numbers on every read

The numbers arrive in any order, so a range may be built from numbers that came far apart in time. At the moment one arrives, we can't tell which numbers will join it later.

The simplest way is to wait. `add_num` only stores the number. When `get_intervals` is called, sort the numbers, count each one once, and walk through them.

In sorted order, a range is a run where each number is one more than the last. So a number that comes right after the previous one grows the current range. Any other number begins a new range.

The picture below runs the first example, which has two reads. Watch what the second read does with the work of the first.

<figure data-figure="sort-each-read"></figure>

Only the 3 was new, but the second read sorted and walked everything again. With `n` numbers stored, an add is O(1) and a read is O(n log n). The space is O(n), because every number is kept, repeats included.

## Keep the ranges in order and update them on each add

Look at what the 3 changed in that example. It touched the 2, and the 5 and the 9 stayed as they were.

A new number can only touch the number just before it and the number just after it. So it can change two ranges at most: the nearest one below it and the nearest one above it.

So keep the ranges between calls, in order. We store two lists, `starts` and `ends`, where position `i` in both belongs to the same range. When a number arrives, find the last range that starts at or before it. Call that range `below`, and the next one in the list `above`. Because `starts` is sorted, a binary search finds the place without looking at every range.

If `below` already holds the number, stop. Otherwise there are four cases:

- **It touches both.** The gap is full, so the two ranges become one.
- **It touches only `below`.** That range now ends at the new number.
- **It touches only `above`.** That range now starts at the new number.
- **It touches neither.** It goes in between them as a range of its own.

The picture below runs the fourth example, one call per step, and meets every case. The two orange ranges are the only ones an add looks at after its search.

<figure data-figure="only-two-ranges"></figure>

### Why it's correct

Ranges before `below` end even lower, and ranges after `above` start even higher. None of them can touch the new number. After each add, the ranges are still in order with a gap between any two, which is what the next search relies on.

The usual mistake is to check one side only. Add 1, then 3, then 2. If the 2 only grows the range below it, the read reports `[1, 2]` and `[3, 3]`, but the answer is `[1, 3]`. The test `join-both-sides-trap` catches this.

### Cost

Say there are `k` ranges. The search takes O(log k). In Python and JavaScript, putting a range into a list or taking one out shifts everything after it, so an add is O(k) in the worst case.

C++ and Java keep a sorted map from each start to its end instead. Nothing shifts there, so an add is O(log k).

A read copies out all the ranges, which is O(k), and the space is O(k). Two ranges always have a missing number between them. So with values from 0 to 10,000, `k` is never more than 5,001, however many numbers arrive.
