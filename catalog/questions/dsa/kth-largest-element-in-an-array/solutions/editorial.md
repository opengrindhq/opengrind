## Sort, then pick

We need the value in one place, but the array comes in no order. No value tells us its own place.

The simplest way is to put them all in order. Sort a copy from largest to smallest. Positions start at 0, so place `k` is at position `k - 1`.

Two slips are common here. One is reading position `k` instead of `k - 1`, which is one place too low. On `nums = [9, 6, 4, 2]` with `k = 2`, it returns 4 instead of 6.

The other is removing repeated values first. Each copy takes its own place, so losing one moves every value below it up. On `nums = [7, 4, 7, 1, 9, 9, 2]` with `k = 3`, the order is 9, 9, 7, so the answer is 7. Without the copies it is 9, 7, 4, and the result is 4.

Sorting takes O(n log n) time, and the sorted copy takes O(n) space. That puts every value in order, when we were asked for only one.

## Keep the k largest in a heap

Take the fourth example, where `k = 3`. Its first four values are 5, 9, 2 and 4. Three of them are bigger than 2, so 2 can't be in place 3. Later values can only push it further down.

That value is finished. The picture below tints the three bigger ones and greys the values not seen yet. Then it crosses out the 2.

<figure data-figure="three-bigger"></figure>

So we only ever need the `k` largest values seen so far. The smallest of those is the bar: a new value must beat it to get in.

We ask for that smallest value again and again. A min-heap fits, because it always has its smallest value on top. It holds only `k` values and never fully sorts them, so each change is cheap.

Go through the array once:

1. While the heap has fewer than `k` values, add the new one.
2. After that, compare the new value with the top. If it is bigger, it replaces the top. If not, skip it.

At the end, the top of the heap is the answer.

In the picture below, orange is the value being looked at, and the shaded band is the bar. Watch it rise. Each value that isn't one of the `k` largest is crossed out, and it never comes back.

<figure data-figure="rising-bar"></figure>

### Why nothing is missed

A value is left out only when `k` other values are at least as big. Those `k` stay in the array, so it is never needed again.

A tie is safe too. If the new value equals the top, keeping either one gives the same answer.

After the last value, the heap holds the `k` largest of the whole array. The smallest of those is in place `k`.

The trap is comparing before the heap is full. On `nums = [3, -1]` with `k = 2`, -1 doesn't beat 3, but there is still room for it. Skipping it returns 3, and the answer is -1.

### Cost

Each of the `n` values makes at most one change to a heap of at most `k` values. A change takes O(log k), so the time is O(n log k). The heap holds `k` values, so the space is O(k).

When `k` is small, that is close to one plain pass. When `k` is close to `n`, it is no faster than sorting.
