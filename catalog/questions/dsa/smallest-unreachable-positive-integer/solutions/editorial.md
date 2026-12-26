## Table of every sum

Trying values one by one is easy to say. But for each value we must know whether any group of elements adds up to it, and there are far too many groups to list.

So go the other way. Put the elements in one at a time and mark every sum they can make. A new element `a` keeps every sum made before. It also adds `a` to each of them. When all the elements are in, read the marks from 1. The first value without a mark is the answer.

The picture below does this for `arr = [1, 2, 5]`. It draws one row for each element. The code keeps a single row and fills it from high sums down to low, so an element is used at most once. Going up on this list, 1 would be added again and again, and the code would return 9 in place of 4.

<figure data-figure="every-sum"></figure>

This is always correct, but the table has a cell for every sum up to the total. With `N` elements and a total of `S`, it takes O(N · S) time and O(S) space. The total can reach a billion, so that is far too slow.

## Keep only the reach

We only want the first value that can't be made. Everything below it can be made, so one number describes it all. Call it `reach`: every value from 1 to `reach` can be made.

What does one more element do to that? The picture below starts with 1 and 2, so `reach` is 3. Then it tries a 3, a 4 and a 5 as the next element. Watch where the blue sums start.

<figure data-figure="one-more"></figure>

So one comparison is enough. If `a` is at most `reach + 1`, take it, and `reach` grows by `a`. If `a` is bigger, `reach + 1` can't be made. The list is sorted, so no later element is small enough to help. Stop there.

The picture below runs this on `arr = [1, 2, 3, 20]`. Watch the lower arrow: it marks the first value not made before each step. Check whether `a` is past it.

<figure data-figure="walk"></figure>

If no element is too big, all of them are taken. Then `reach` is the total, and the answer is one more. A list that doesn't start with 1 stops at once, and the answer is 1. This kind of scan, which decides each element once and never goes back, is called a greedy method.

### Why nothing is missed

Taking `a` makes `a` alone, and `a` on top of each value up to `reach`. That covers every value from `a` to `reach + a`. When `a` is at most `reach + 1`, this stretch meets the old one, so no value is left out.

When `a` is bigger, a sum that uses `a` or a later element is past `reach + 1`. A sum of the earlier elements is at most `reach`, because `reach` is their total. So nothing makes `reach + 1`.

### Traps

**Counting elements.** The picture below shows this idea on the same list. An element of 3 adds three to `reach`, not one.

<figure data-figure="by-place"></figure>

**Total plus one.** For `[1, 2, 5]` this gives 9, but 4 can't be made. It is right only when no element is too big.

**The smallest value not in the list.** For `[1, 2, 4]` this gives 3, but 1 + 2 makes 3.

**Refusing `a` equal to `reach + 1`.** For `[1]` this returns 1, but the 1 makes it. The answer is 2.

### Cost

Each element is looked at once at most, so the scan takes O(N) time. It keeps one number, so it takes O(1) space.
