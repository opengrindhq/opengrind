## Sort, then count back from the end

The elements we want can be anywhere in the array, mixed in with the ones we don't. It would be easier if they all sat together.

Sorting does that. In a copy sorted from smallest to largest, every element greater than `k` is at the right end. So start at the right and count until you meet one that is not greater. Everything to its left is the same size or smaller, so it can't count either.

The picture below runs this on the first example, where `k` is 4. Watch the last step: one element is crossed out without being read.

<figure data-figure="count-back"></figure>

The answer is right, but look at what it cost. Sorting n elements takes O(n log n) time, and the sorted copy takes O(n) space. All that work only saves us a few comparisons at the end.

## Count in one pass

To sort, we compared the elements with each other. The question never asks for that. **Whether an element counts depends only on that element and `k`.** Its position doesn't matter, and neither do the other elements.

So leave the array as it is. Keep a total that starts at 0, go over the elements once, and add 1 for each one greater than `k`. Going over a list once like this is called a linear scan.

In the picture below, each element is a column and the grey band is as high as `k`. Watch the 4: its column reaches the edge of the band but doesn't rise out of it.

<figure data-figure="one-pass"></figure>

### Why it's correct

After each step, the total is the number of elements so far that are greater than `k`. It starts at 0, before any element is read. Each step then adds 1 if the new element counts, and nothing if it doesn't. After the last element, the total covers the whole array.

We can't stop early. Without sorting, a small element says nothing about the ones after it. In the first example the last 9 counts.

### The trap: equal is not greater

"Strictly greater" means `>`. Writing `>=` also counts every element equal to `k`. The next picture runs that mistake on `counts = [3, 3, 4, 4, 5, 5]` with `k = 4`. It returns 4, but the answer is 2.

<figure data-figure="equal-counted"></figure>

A test with no element equal to `k` can't catch this. So always try one that has it.

### Cost

There is one comparison for each of the n elements, so this is O(n) time. No method can do better on an unsorted array, because any element it skips might count. We store only the total, so the extra space is O(1).
