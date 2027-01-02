## One pass over the array

The rule for a good element is short. What goes wrong is at its edges: an element near an end has nothing on one side, and two equal elements are easy to get wrong.

Start with a version that follows the rule word for word. For each element, search the whole array for the elements exactly `k` places away, and compare with them. An array of 100 elements takes 100 searches of 100 positions, so 10,000 looks. That is O(n²) time.

The search is wasted, because we already know where those elements are. From position `i`, they can only be at `i - k` and `i + k`. So go straight to those two positions. That is at most 200 comparisons for 100 elements, and no search.

Call the two positions `before` and `after`. For each element, ask two things:

1. Is `before` outside the array, or is `nums[i]` strictly bigger than `nums[before]`?
2. Is `after` outside the array, or is `nums[i]` strictly bigger than `nums[after]`?

If both answers are yes, the element is good, so add it to `total`.

The picture below runs this on the first example, where `k` is 3. Watch the pointers `before` and `after`. Near an end, one of them is missing, and the other one decides alone.

<figure data-figure="walk"></figure>

### Why it's correct

Whether an element is good depends on those two positions and nothing else. We look at each one that exists and skip each one that doesn't, just as the rule says. Every element is visited once, so no good element is missed or added twice.

At least one of the two positions always exists, because `k` is at most half the length.

### Check the position first

The order inside each question matters. Ask whether the position is outside before reading it. In Python, `nums[-3]` is not an error: it reads the third element from the end. On the first example, that compares the first 5 with the 9. The 5 is lost, and the total is 21, not 26.

Visiting only the positions that have both `before` and `after` avoids bad reads, but it skips the ends. On the first example only position 3 is left, and the total is 0.

### A tie is not bigger

Writing `>=` for `>` looks harmless. The picture below makes that one change, with `k` equal to 1. Watch the first and last 4, which only tie with the 4 beside them.

<figure data-figure="ties"></figure>

Both are counted, so the total is 17. Only the 9 is good, and the answer is 9.

### Cost

Each element takes at most two comparisons, so this is O(n) time. We store a total and a few positions, so it is O(1) space. Any element could be good, so every one has to be read, and no solution can take fewer than `n` steps.
