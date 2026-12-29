## Add up both parts at every index

Each index splits the array into two parts that overlap at one element. The task is easy to check at one index. The hard part is doing it at every index without repeating the work.

Start with the direct way. For each index `i`, add up the elements from 0 through `i`. Then add up the elements from `i` to the end. Add the two sums, and keep the smallest result.

The picture below walks the fourth example, `[4, 1, -3, 5, 2]`. The list is drawn twice, once for each part. Look at column `i`: it is coloured in both copies, because that element is in both parts. The grid beside them shows which numbers each index had to read.

<figure data-figure="both-parts"></figure>

This is correct, because it follows the definition at every index. But each index reads the whole array again. For 5,000 elements that is about 25 million additions. The time is O(n²). The space is O(1), since only a few sums are kept.

## Running total

From one index to the next, the first part gains one element. So we can carry its sum along instead of starting again.

The second part needs one more idea. The elements before `i` and the elements from `i` onward make up the whole array. So the second part is the total minus the sum before `i`.

Find the total once, then walk left to right. At each index:

1. Take the second part: the total minus the sum so far, which does not include element `i` yet.
2. Add element `i` to the sum so far. That is the first part.
3. Add the two parts, and keep the smallest result.

The picture below runs this on the same example. Watch the grid: each row now reads one number and skips the rest. The sums under the two copies are the same as before.

<figure data-figure="running"></figure>

A sum carried along like this is called a prefix sum. The sum from an index to the end is called a suffix sum.

### Why it's correct

Every element is either before `i`, or at `i` or later. No element is in both groups. So subtracting the sum before `i` from the total leaves exactly the second part. Every index is tested, so the smallest special sum can't be missed.

### The slip that breaks it

The order of steps 1 and 2 matters. If element `i` joins the sum first, the subtraction removes it from the second part. The picture below shows what happens when the second part starts at `i + 1`.

<figure data-figure="skipped-element"></figure>

Every index gives 9, the plain sum of the array. The test with five threes catches this too: the answer is 18, and the slip gives 15.

### A shorter way to say it

Look at the special sums again: 13, 10, 6, 14 and 11. The total is 9, and each one is 9 plus the element at that index. That always holds: the two parts cover every element once, and element `i` a second time.

So the answer is the total plus the smallest element. Here that is 9 + (−3) = 6. The code becomes one line, at the same cost. In an interview, give the reason before you write that line.

### Cost

One pass finds the total and one pass tests every index, with constant work each time. That is O(n) time. Only the total, the running sum, the current sums and the smallest result are kept, so it is O(1) space.
