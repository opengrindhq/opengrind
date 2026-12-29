## Sort the left side

The list is in no order, so the smaller values can be anywhere. Some of them even come after `k`, where they don't count.

One way is to put the values in order first. Copy the values before `k` and sort the copy. Every value smaller than `arr[k]` is now at the front, so count from the front and stop at the first one that is not smaller.

The picture below walks the fourth example, where `k` is 5 and `arr[k]` is 5. Watch where the count stops.

<figure data-figure="sorted-left"></figure>

It is correct, because after the first value that is too large, the rest are larger still. If every value is smaller, the count simply reaches the end of the copy.

The copy matters. Sorting `arr` itself moves `arr[k]` and mixes in the values after `k`. On `arr = [9, 8, 7, 6, 5]` with `k = 4`, that mistake gives 4, but the answer is 0.

Sorting `k` values takes O(k log k) time, and the copy takes O(k) space. We paid to put the values in order, but the question only asks how many there are.

## One pass over the left side

Take one value before `k`. It is either smaller than `arr[k]` or it isn't. The other values don't change that, and neither does its place on the left.

So each value can be checked alone. Keep a count, go through the positions before `k`, and add 1 for each value smaller than `arr[k]`. Checking every item once like this is called a linear scan.

The picture below draws the same list as columns, with a line at the height of `arr[k]`. Watch which columns end below the line: each of those adds one.

<figure data-figure="under-the-line"></figure>

### Why it's correct

The loop covers exactly the positions 0 to `k - 1`. Each one is checked once, so no value is missed or counted twice. When `k` is 0 the loop never runs, and the count stays 0.

Two near misses give wrong counts:

- **Going past `k`.** The loop must not run over the whole list. On `arr = [9, 2]` with `k = 0`, that counts the 2 and returns 1. The answer is 0, because nothing comes before the 9.
- **Stopping at the first larger value.** That was safe in the sorted copy, but this list has no order. In the picture, the very first value is 6, which is too large. Stopping there returns 0 and misses both the 2 and the 4.

### Cost

There is one comparison for each of the `k` values before position `k`, so this takes O(k) time. When `k` is the last position, that is the whole list, O(n). Only the count and `arr[k]` are kept, so it takes O(1) space.

We can't do better on an unsorted list. A value we skip might be smaller or larger, and the count depends on which.
