## Walk both halves together

The answer jumps back and forth between two parts of the array. The first value comes from the start, the next from the middle, then back near the start again. We need to know which index to read each time.

One way is to copy the halves into two new lists, then take from each in turn. That works, but the copies take O(n) more space, and they aren't needed. The index of every value can be worked out.

Look at two values that sit side by side in the answer as a pair. One is at place `i` of the first half, which is index `i`. The other is at place `i` of the second half. That half starts at index `n`, so the value is at index `n + i`. **The two values of a pair are always `n` apart.**

So one loop is enough. For each `i` from 0 to `n - 1`, add `nums[i]` to the answer, then its partner `nums[n + i]`.

The picture below runs this on the second example. Watch the two pointers: they move right together, and the gap between them never changes.

<figure data-figure="walk"></figure>

The value 3 appears twice in the first half. That causes no trouble, because the loop goes by index and never compares values.

Reading two parts of an array side by side like this is a form of two pointers. Here both move in the same direction, at the same speed.

### Why it's correct

As `i` goes from 0 to `n - 1`, it reads each index of the first half once. In the same turns, `n + i` goes from `n` to `2n - 1`, which is each index of the second half once. So no value is missed or used twice.

Both indexes only move right, so each half keeps its order. Each turn adds the first half's value before its partner, so the halves take turns.

### The trap: starting from the far end

A common slip is to start the partner at the last index and move it left, as many two-pointer problems do. The picture below does this on `[2, 9, 4, 6, 1, 8, 3, 5]`, with `n = 4`.

<figure data-figure="backwards"></figure>

The first half's values land in the right slots. The second half comes out backwards, so the slots between them are wrong.

### Cost

The loop runs `n` times, and each turn reads two values and writes two. That is O(n) time. The answer holds `2n` values, so it takes O(n) space. Beyond the answer, we store only two indexes.
