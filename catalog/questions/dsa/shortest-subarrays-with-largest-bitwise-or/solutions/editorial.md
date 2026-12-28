## Scan forward from each start

There are two things to find for each index: the largest OR, and how soon a run reaches it.

The first is easy. OR never loses a bit: once an element puts a 1 in the result, it stays. So a longer run never has a smaller OR. The largest OR from index `i` is the OR of everything from `i` to the end.

For the second, go back to `i` and take elements one at a time. Stop when their OR equals that total. No shorter run reaches it, so this is the answer for `i`.

The picture below does this for every start in `nums = [1, 2, 0, 5, 2, 0]`. Watch how the same elements are read again in row after row.

<figure data-figure="each-start"></figure>

Each start reads the whole rest of the list, so the time is O(n²). Apart from the answer, it stores only a few numbers, so the space is O(1). With 100,000 elements, that is about 5 billion reads, which is too slow.

## Keep the first holder of each bit, moving left

Look at the total one bit at a time. If a bit is in the total, the run must take in some element that has it. The first such element from `i` on is enough. **So the run must reach the first holder of every bit, and it ends at the farthest of them.**

Finding those first holders again for each start would be slow. Walk from the last index to the first instead. When we step to index `i`, its element comes before everything seen so far. So it becomes the first holder of every bit it has. All other bits keep the holder they had.

Keep an array `nearest` with one index for each bit, and -1 for a bit not seen yet. At each step:

1. For every bit in `nums[i]`, set that bit's index to `i`.
2. Let `far` be the largest index in `nearest`, or `i` if that is larger.
3. The answer is `far - i + 1`.

The picture below runs this on the same list, with a row for each bit. The code keeps 30 bits, but only three appear in this list. Watch index 1: its 2 replaces the one at index 4, so the run ends sooner.

<figure data-figure="first-holders"></figure>

### Why it's correct

A run that stops before `far` misses the first holder of some bit, so it misses that bit. Its OR is smaller than the total. A run that ends at `far` has a holder of every bit, so its OR is the total. So `far` is the earliest end that works.

If only zeros are left, no bit has a holder. The total is 0, and one element already gives it. That is why `far` is never less than `i`.

### The traps

It is tempting to stop when the OR equals the largest element left. The picture below runs that idea on `nums = [2, 1, 2]`.

<figure data-figure="largest-value"></figure>

Bits from different elements add up, so 2 and 1 make 3. The largest element says nothing about that.

Another slip is to keep the last holder of a bit instead of the first. On `nums = [3, 1, 4, 2]`, that makes the run from index 0 wait for the 2 at the end. It gives 4, but the 3 already has that bit, and the answer is 3.

### Cost

Elements are at most 10^9, which fits in 30 bits. Each index looks at all 30 bits twice, so the time is O(n log C), where C is the largest value. That is about 6 million small steps for 100,000 elements. The 30 indexes take O(log C) space, besides the answer.
