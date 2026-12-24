## Scan from the left

Your code can't see the values. It can only ask for one at a time, and it gets 100 asks.

The simplest way reads index 0, then 1, and stops at the first match. That is the smallest index, so the answer is right.

But there can be 10,000 values. On `large-target-on-fall` the target is at index 5179, so the scan needs 5,180 calls. That is O(n) time and O(1) space, and far past the limit. Each call must rule out about half of what is left.

## Find the peak, then search each side

The values as a whole are not in order. But each side of the highest value is: the left side only rises, and the right side only falls. A binary search works on a side like that. So first find the highest value, the peak.

### Two reads show the slope

One value alone says nothing about where the peak is. Two values side by side do. Read `mid` and the index after it:

- **The second is larger.** We are still climbing, so the peak is after `mid`.
- **The second is smaller.** The way down has begun, so the peak is at `mid` or before it.

Either way, about half the range is gone. The picture below runs this on the fourth example. The columns show the mountain, and the cells show what the code has read. Watch the crosses close in on the peak.

<figure data-figure="find-peak"></figure>

A fall keeps `mid`, because `mid` may be the peak itself. A climb can drop `mid`, because the value after it is larger.

### Search the rising side first

Now each side is a list in order, and a binary search can look for the target in it. Read the middle of the side. If it isn't the target, it tells us which half can't hold it.

The two sides run in opposite directions, so the same read means opposite things. Take a middle value above the target. On the rising side, the target can only be before it. On the falling side, it can only be after it.

The picture below continues the fourth example, looking for 4.

<figure data-figure="search-sides"></figure>

Every index on the rising side is smaller than every index on the falling side. So a match on the rising side is the answer, and we can stop there. We search the falling side only when the rising side has no match.

Each side holds a value at most once, because it never repeats while it rises or falls. So the first match in a side is its only one.

### The trap: the falling side first

The target can be on both sides. The picture below looks for 3 in the first example, on the falling side first.

<figure data-figure="falling-first"></figure>

It returns 6, but the answer is 1. The right order finds 3 at index 1 and never searches the falling side.

### Cost

Halving 10,000 values down to one takes at most 14 steps. The peak search makes two calls at each step, so at most 28. Each side then takes at most 14 more, one call a step. That is 56 calls at most, well inside 100.

So the time is O(log n), and we keep only a few numbers, so the space is O(1). On a list as short as the fourth example the scan makes fewer calls. The halving pays off as the list grows.
