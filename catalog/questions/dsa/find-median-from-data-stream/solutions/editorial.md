## Sort the numbers on every median

The numbers keep coming, and the median can be asked for after any of them. Every new number can move the middle.

The simplest way is to keep every number in a list, in the order it arrives. When the median is asked for, sort a copy and read the middle. With an odd count that is one number. With an even count it is the average of the two in the middle.

The picture below runs this on the first example, one call per step. Watch the second `find_median`: it sorts all four numbers again, though three of them were sorted one call before.

<figure data-figure="sort-each-time"></figure>

It is correct, since the sorted copy is the definition of the median. But each median costs O(n log n) time to sort. With 50,000 calls, tens of thousands of them on a long list, that is far too slow. The list takes O(n) space.

## Keep the list sorted

Sorting again throws away the order we already had. A new number only needs its own place in it.

So keep the list sorted from the start. Binary search finds where a new number belongs in O(log n) steps. Insert it there, and the median is the middle, read in O(1).

The picture below runs it on the same calls. Watch `add_num(-2)`: it belongs at the front, so every number already there shifts one place right, tinted.

<figure data-figure="sorted-list"></figure>

That shift is the cost: O(n) per `add_num`, since one number can move all the others. Moving a block of memory is fast, so at 50,000 calls this still passes. But it grows with the list, and the median only ever reads one or two numbers of it.

## Two heaps

The median only needs the middle of the sorted numbers. Cut the sorted numbers there into a lower half and an upper half. The median is the largest number of the lower half, or the average of that and the smallest number of the upper half. Nothing inside either half needs to be in order.

A heap keeps exactly that: its largest (or smallest) item on top, ready to read, and it adds or removes an item in O(log n). The lower half is a max-heap, with its largest on top. The upper half is a min-heap, with its smallest on top.

Two rules keep the halves right:

1. Every number in the lower half is at most every number in the upper half.
2. The lower half has as many numbers as the upper half, or one more.

To add a number, put it in the lower half, then move the lower half's largest across to the upper half. Whatever crosses is the biggest below, so rule 1 holds. If the upper half now has more, move its smallest back down, and rule 2 holds.

The picture below runs it on the same calls. Watch the two tops, pointed at: they sit side by side at the cut, and `find_median` reads nothing else.

<figure data-figure="two-halves"></figure>

### Why it's correct

By the two rules, the lower half is exactly the smaller half of the sorted numbers, with the middle one when the count is odd. So its top is the middle, or the lower of the two middles. The upper half's top is the other middle.

The crossing step is the one a near miss leaves out. Put each number in the lower half and only fix the sizes, and a big number can stay below. On 1, 5 and 9 that returns 9, but the median is 5.

<figure data-figure="balance-only-trap"></figure>

The other trap is the average. The median of 3 and 8 is 5.5, so divide by 2 as a decimal, not with whole-number division.

### Cost

Each `add_num` does at most five heap operations of O(log n) each, so it is O(log n) time. Each `find_median` reads one or two tops, which is O(1). The two heaps hold every number once, so the space is O(n).
