## Slide each value into place

A value's final place depends on every other value in the list. Without the built-in sort, we have to find all those places ourselves.

The simplest way is the one people use for a hand of cards. Keep a sorted front part. Take the next value, slide it left past every larger one, and drop it there. This is called insertion sort.

The picture below runs it on the fourth example. Watch the blue values: each one had to move to make room.

<figure data-figure="slide-in"></figure>

It is always correct, because the front part is sorted after every step. But look at the last step: one small value made all the others move. If the list starts in reverse order, every step is like that. For 50,000 values that is about 1.25 billion moves.

That is O(n²) time and O(1) extra space, which is too slow.

## Heap sort

Work from the other end. The largest value belongs in the last position, the next largest just before it, and so on. So we need the largest value left, again and again. Scanning for it each time is O(n²) once more.

The scans are slow because each one forgets what the last one learned. So keep the values half in order: enough to know the largest, and cheap to repair when it leaves.

### Put the largest value on top

Read the list as a tree, level by level, as in the picture below. The children of position `i` are at positions `2i + 1` and `2i + 2`, so nothing extra is stored for the tree.

<figure data-figure="list-as-tree"></figure>

Now make every parent at least as large as its children. A tree like that is called a max-heap, and its top is the largest value of all.

To repair one parent, swap it with its larger child, and keep going down until no child is larger. This is called sifting down. It only works if the parts below are already right, so start at the last parent and go back to the top.

### Take the top, repair, repeat

The top belongs at the end of the list, so swap it with the last value. It is now finished, and the tree is one value smaller.

Only the new top can be out of place, so one sift down repairs the tree. Repeat until one value is left.

The picture below runs both parts. The first three steps put the largest value on top. Each step after that finishes one value, and the green part grows from the end.

<figure data-figure="heap-run"></figure>

### Why it's correct

After each repair, the top is the largest value left. So the end of the list fills with the largest, then the next largest, down to the smallest.

There are two easy slips:

- **Sifting too far.** The sift must stop before the finished values. If it runs to the end of the list, it pulls them back in: `[2, 1]` comes out as `[2, 1]`.
- **Building from the top down.** The parts below aren't right yet, so a large value can get stuck. On the fourth example, 9 and 8 come out in the wrong order.

### Cost

A tree of `n` values has about log₂ n levels: 16 for 50,000 values. A sift goes down one path, so it takes O(log n) steps. There are fewer than `2n` sifts, so the time is O(n log n), whatever order the list starts in.

The list is sorted in place, so the extra space is O(1). The Python code copies the list first, only to leave the caller's list unchanged. Sort `nums` itself and that O(n) copy goes away.

Merge sort is also O(n log n), but it needs a second list to merge into, which is O(n) extra memory.
