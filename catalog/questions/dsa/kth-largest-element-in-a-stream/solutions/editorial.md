## Sort everything on every add

The answer can change with every arrival, and the values come in no order. So no value tells us its own place.

The simplest way is to keep every value in a list. On each `add`, append the new value and sort the list from largest to smallest. Positions start at 0, so place `k` is at position `k - 1`.

The picture below runs this on the first example, one call per step. Watch the bracket: every call sorts the whole list again.

<figure data-figure="sort-each-time"></figure>

It is correct, since a sorted list is the definition of place `k`. A repeated value sits in the list once for each arrival, so it takes that many places. Storing the values in a set would lose the repeats. On `k = 2` with `[7, 7, 3]`, adding 1 should return 7, but a set gives 3.

With `n` values stored, each `add` costs O(n log n) time. The list takes O(n) space.

## Keep the list sorted

The list was already in order before the new value came. Only that one value needs to find its place.

So sort the starting values once, smallest first. On each `add`, use binary search to find where the new value belongs, and insert it there. The answer is the `k`th value from the right end.

In the picture below, the bracket covers the values that move to make room. Watch `add(3)`: it belongs at the front, so all the others move.

<figure data-figure="sorted-list"></figure>

Finding the place takes O(log n) steps. Making room for the value can move every other one, so each `add` is O(n). The space is still O(n).

## A max-heap of everything

We only ever read the largest few values. The order of the rest is wasted work.

A max-heap keeps its largest value on top, and adds or removes one in O(log n). So put every value in one. To answer, take the top out `k` times: the last one out is in place `k`. Then push them all back, because a later call may need them. The picture below shows the values each call takes out.

<figure data-figure="pop-and-return"></figure>

Each `add` costs O(k log n), so this helps only when `k` is small. With `k` at 10,000 it is slower than the sorted list. It still stores all `n` values.

## Keep only the k largest

Look at `add(5)` in the first example, where `k = 3`. The values are now 10, 4, 7 and 5. Three of them are bigger than 4, and nothing ever leaves the stream. So 4 can never be in place 3 again.

That holds at every step. Once `k` other values are at least as big as a value, we can forget it. So keep only the `k` largest values. The smallest of those is the answer, and it is also the bar a new value must beat.

We need that smallest value on every call, and sometimes we replace it. A min-heap fits, because it always has its smallest value on top.

On each `add`:

1. If the heap has fewer than `k` values, push the new one.
2. Otherwise, if the new value is bigger than the top, it replaces the top.
3. Return the top.

The constructor passes each starting value through the same steps.

In the picture below, orange is the value that just arrived, and the shaded band is the bar. Watch it rise and never fall. Each value that isn't kept is crossed out, and it never comes back.

<figure data-figure="rising-bar"></figure>

### Why it's correct

A value is left out only when `k` others are at least as big. Those stay in the stream for good, so the answer never needs it. A tie is safe too: if the new value equals the top, keeping either one gives the same answer.

Two slips break this:

- **Not trimming the start.** `nums` can hold more than `k` values. Put them all in the heap, and its top is too small. With `k = 2` and `[6, 1, 9, 4]`, adding 5 should return 6, but the untrimmed heap returns 4.
- **Comparing before the heap is full.** `nums` can be one value short. With `k = 3` and `[5, 2]`, adding 7 must push it, not replace the 2. The answer is 2.

### Cost

A change to a heap of `k` values takes O(log k), so each `add` is O(log k) time. The constructor does that for each of the `n` starting values, which is O(n log k). The heap never holds more than `k` values, so the space is O(k).
