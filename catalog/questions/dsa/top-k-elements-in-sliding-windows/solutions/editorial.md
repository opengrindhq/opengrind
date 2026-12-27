## Sort every window

The largest values of one window tell you little about the next. When the largest leaves, some smaller value you passed over may have to take its place.

The simplest way is to start again each time. Copy the window, sort it from largest to smallest, and list the first `top` values.

The picture below does this on the first example, one window per step. Watch the grey cells: those values were sorted in the row above, and are sorted again.

<figure data-figure="every-window"></figure>

It is correct, because every window is looked at in full. But with 100,000 values and a window of 50,000, there are about 50,000 windows to sort. For `n` values, that is O(n · size · log size) time. The copy of one window takes O(size) space, besides the answer.

## Keep one heap and skip the old values

When the window slides, one value joins and one leaves. Everything between them stays.

A max-heap suits the value that joins. It takes a new value in O(log n) time and always hands out the largest value it holds. So put every value in one heap, and take out `top` of them for each full window.

The value that leaves is harder. It can sit anywhere in the heap, and a heap has no quick way to find it.

**So don't look for it. An old value does no harm until it comes out of the heap, and its position then shows that it is old.** Store each value with its position. If the position is left of the window, throw the value away and take the next one. The window only moves right, so an old value is never needed again. Leaving a removal until the value comes up is called lazy deletion.

The values we list are different. They may be among the largest in the next window too, so they go back into the heap.

In the picture below, the heap hands out the tallest column it holds each time. Watch the 4, then the 7, come out too late and get crossed out.

<figure data-figure="lazy-heap"></figure>

### Why nothing is missed

Every value inside the window is in the heap. It went in when the window reached it. It is thrown away only once it is outside, and it goes back each time it is listed. The heap hands values out from largest to smallest. So the first `top` that are inside the window are its largest.

### Where it goes wrong

- **Checking only the first value out.** An old value can come second. In the second window of `[4, 1, 7, 2, 9, 3]`, the 7 is fine, but the old 4 is right behind it. Clear old values once per window, and you list `[7, 4]` instead of `[7, 2]`. Check before every value you take.
- **Not putting the listed values back.** In the same example, the 7 belongs to three windows. Without the put-back, the heap runs empty at the third.
- **Keeping only `top` values.** A small value can matter later. With `nums = [2, 3, 50, 4, 1, 2, 3]`, `size = 3` and `top = 1`, the 4 looks useless next to the 50. Once the 50 leaves, the 4 is the answer.

### Cost

Each of the `n` values goes in once as it arrives, and is thrown away at most once. Each window also takes out `top` values and puts them back. With `w` windows, that is O((n + w · top) · log n) time. Since `top` is at most 50, this is fast even for the widest window.

The heap can hold old values that never came up. If the values only rise, nothing is ever thrown away. So the space is O(n).
