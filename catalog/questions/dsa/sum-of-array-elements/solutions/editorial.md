## Add up in one pass

You can't see the sum of a long array at a glance. So the real question is what to remember while you read it.

Start with the plainest way, which is to do it by hand. To add 10, 0, -10 and 3, you don't hold all four elements in your head. You say 10, then still 10, then 0, then 3. After each element you remember one number: the sum of everything read so far. That is one addition for each element.

That is the whole insight. The sum with one more element is the last sum plus that element, so nothing earlier has to be added again.

Keep one number, `total`, starting at 0. Go through the array once and add each element to `total`. After the last element, `total` is the answer. A sum that grows by one element at a time like this is called a running total.

The picture below does this on the second example. Watch the arrow: each new total needs only the total before it and one element.

<figure data-figure="one-total"></figure>

The picture keeps the older totals so you can follow them. The code doesn't. It overwrites `total` each time.

### Why it's correct

Before the loop, nothing is added and `total` is 0. Each pass adds one element, so `total` is always the sum of the elements read so far. The loop reads every element once. So at the end, `total` is the sum of them all.

### Two near misses

The first is adding only the positive elements. The picture below runs that on the same example.

<figure data-figure="wrong-skip"></figure>

It returns 13, and the answer is 3. Zero can be skipped safely, but a negative element has to lower the total. On `[-5, -8, -1]` this version skips everything and returns 0 instead of -14.

The second is stopping one element early. On `[-7]` a loop that leaves out the last element never runs, so it returns 0 instead of -7. Looping over the elements themselves, without an index, avoids this.

### Cost

Each element takes one addition, so this is O(n) time. We store only `total`, so it is O(1) space.

No slower method is worth writing first, and none can be faster. Changing any element changes the sum, so every element has to be read.

Many languages have this loop built in, such as `sum(nums)` in Python. It does the same work at the same cost.
