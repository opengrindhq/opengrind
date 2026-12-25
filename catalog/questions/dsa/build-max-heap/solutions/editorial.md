## Add one value at a time

A small value near the root is easy to spot. But moving it down can put it above another value that is larger. We need an order of work where each fix stays fixed.

The simplest way is to grow a heap. The first value alone is a max-heap. Add the next value at the end, under its parent. While its parent is smaller, swap the two, so the value climbs one level. Stop when the parent is at least as large, or at the root.

The picture below adds the first example's values in order. Watch the green part: it is a heap after every step.

<figure data-figure="one-at-a-time"></figure>

A swap never breaks the other child. That child was no larger than the old parent, and the new one is larger still.

The array has about log₂ n levels, and a value may climb all of them. That is O(n log n) time and O(1) space. For 10,000 values in increasing order, it makes 113,631 swaps. It is fast enough here, but we can do better.

## Work from the last parent back to the root

At least half the positions have no children, so each of those is already a heap. Start from them and join small heaps into larger ones. The last parent is at position `n / 2 - 1`, rounded down. Work from there back to position 0.

At each position, both parts under it are already heaps. Only the value on top can be wrong. Swap it with its larger child, and repeat from its new place until no child is larger. This is called **sift down**: the value sinks.

The picture below runs this on the same example. Watch the green parts join up.

<figure data-figure="from-last-parent"></figure>

### Why it's correct

The larger child must be the one to move up, because the other child ends up under it. The other part did not change, so it is still a heap. The part the value sank into has the same problem, one level lower. The value runs out of levels in the end, so every sink finishes with a heap.

When the root is done, the whole array is one heap.

### What breaks it

**Swapping only once.** A swap puts a new value on top of a heap that was fine. The picture below stops after one swap and leaves 3 above 4. The test `cascade` catches this too.

<figure data-figure="one-swap-only"></figure>

**Skipping the root.** Position 0 is a parent too. A loop that stops at position 1 leaves `[1, 5, 3]` unchanged.

**Going from the root forward.** The parts below aren't heaps yet. In `[1, 2, 3, 4, 5, 6, 7]`, the 7 rises only as far as position 2, and 3 ends up on top.

### Cost

The two ways differ in which values travel far. The picture below counts the most swaps each of 15 values can need.

<figure data-figure="swaps-by-level"></figure>

About half the values start on the bottom level. Climbing, they have the longest way to go. Sinking, they don't move at all. A quarter can sink one level at most, an eighth two, and so on. Those add up to less than `n` swaps in total, so the time is O(n). For 10,000 values that is at most 9,995 swaps.

Each step of a sink also makes two comparisons, which doesn't change that. The values move inside the array, so the space is O(1).
