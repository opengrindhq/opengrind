## Check every value to the right

Each value's answer is somewhere after it, but the first greater value you meet may not be the smallest one.

So the simplest way is to look at all of them. For each position, compare the value with every later one. Keep the smallest that is greater.

The picture below does this on `[4, 9, 2, 4, 6]`. The grid has a cell for every pair: the row is the value, the column is one after it. Watch the first row, where the answer changes from 9 to 6.

<figure data-figure="every-pair"></figure>

This is correct, because no later value is skipped. But 10,000 values make about 50 million pairs. That is O(n²) time. Apart from the result it stores a few numbers, so the space is O(1). The waste is that each position reads the same later values again.

## Sorted values seen from the right

Two changes remove that waste.

First, walk from the right end. When you reach a value, the ones you have already passed are exactly the ones after it. Nothing has to be read again.

Second, keep the passed values in sorted order. Then they split at one place: the values that are not greater come first, and the greater ones follow. The value standing at that place is the smallest greater one, which is the answer.

The picture below runs this on the same list. In the "before" row, the greater values are blue and the smallest of them is green. The green value becomes the result. Then the current value, in orange, goes in at that same place.

<figure data-figure="keep-in-order"></figure>

Because the values are in order, you can find the place by halving: check the middle one, then drop the half that can't hold it. That is binary search. Some languages also have a sorted set, a collection that keeps its values in order. It can be asked directly for the smallest value above a given one. That is `upper_bound` on a C++ `set` and `higher` on a Java `TreeSet`.

### Why it is correct

At each step the row holds every later value and nothing else. It is in order, so no value before the place is greater, and no greater value is smaller than the one at it. If the place is past the end, no later value is greater, so the result stays -1.

The trap is the equal value. The place must be after every copy of it. Python's `bisect_left` stops before the first copy. On `[3, 5, 3, 7]` it gives the first 3 the answer 3, but the answer is 5. Use `bisect_right`.

A set keeps one copy of equal values and a list keeps them all. Both work, because a second copy never changes which value is the smallest greater one.

### Cost

A sorted set finds a place and adds a value in O(log n) steps. With `n` values that is O(n log n) time. It holds at most `n` values, so the space is O(n).

Python and JavaScript have no built-in sorted set, so their code keeps a plain sorted list. Finding the place is still O(log n), but each insert shifts the values after it. In the worst case that is O(n²) shifts in total. A shift is a quick memory copy, so 10,000 values are no problem. For much longer lists, use a balanced tree.
