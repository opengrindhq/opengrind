## Check again after each step

A step removes the first three elements, whether they repeat or not. So one repeat near the right end can force almost the whole array out.

The simplest way is to do what the question says. Before each step, check what is left. If some value repeats, take one more step and check again.

To check, put the elements that are left into a set, which holds each value once. If the set is smaller than the number of elements left, some value repeats.

The picture below runs this on `nums = [1, 1, 2, 2, 3, 3, 4, 4, 5, 5]`. Watch the bottom row, which counts the elements each check reads.

<figure data-figure="check-again"></figure>

This is correct: it tries 0 steps, then 1, then 2, and returns the first count that works. If nothing else works, the array ends up empty, and an empty array has no repeats.

But every check reads the right-hand elements again. With `n` elements there can be about `n / 3` checks, so the time is O(n²). The space is O(n). For the 100 elements allowed here that is under 2,000 reads, so it passes.

## One pass with a set

Whatever the steps remove, what is left is always a tail of the array: its right-hand part. So turn the question around. How long can a tail be before a value repeats in it?

Read from the right, and keep a set of the values met so far. An element whose value is not in the set can stay. Stop at the first value that is already there.

The picture below runs this on the first example, `nums = [2, 2, 7, 8, 9, 10]`. Watch the set: the pass ends at position 0, because 2 is already in the set.

<figure data-figure="keep-from-the-right"></figure>

The code calls the leftmost element that can stay `start`. Positions count from 0, so exactly `start` elements stand before it, and all of them must go. Each step removes three, so divide `start` by three and round up. In code that is `(start + 2) // 3`.

### Why nothing is missed

- **Fewer steps fail.** They leave the element where the pass stopped. Its value is also further right, so it still repeats.
- **This many steps work.** They leave part of the tail that can stay, or nothing. Taking elements out of a tail with no repeat can't make one.

If the pass never meets a repeat, `start` is 0 and no step is needed.

### Three near-misses

**Stopping at the first repeat from the left.** A later repeat can still be there, as the picture below shows on `nums = [1, 2, 1, 3, 3]`.

<figure data-figure="first-repeat"></figure>

**Rounding down.** On `nums = [1, 2, 2]`, two elements must go. Rounding `2 / 3` down gives 0 steps, but the answer is 1.

**Counting the extra copies.** The array with two each of 1 to 5 has five extra copies, which suggests two steps. Two steps leave `[4, 4, 5, 5]`. A step can't pick out copies, so the answer is 3.

### Cost

Each element is read at most once, and a set lookup takes constant time on average. So the time is O(n). The set can hold every element's value, so the space is O(n). Values here are at most 100, so the set never holds more than 100 of them.

With arrays this short, both ways are fast. The gain is that no element is read twice.
