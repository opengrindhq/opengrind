## Check each cut

A cut can look fine and still be wrong. One small value near the end of the array is enough to spoil it.

So look at both sides. A cut fails when some value on the left is bigger than some value on the right. Two numbers settle it: the largest on the left and the smallest on the right. If the largest is no bigger than the smallest, the cut is good.

Try the shortest left part first, then one value more each time. The first good cut is the answer.

The picture below does this on the first example. Watch the 1 at position 3. It spoils every cut before it.

<figure data-figure="each-cut"></figure>

This is correct, because it tests the cuts from shortest to longest. But every test reads the whole array again. For `n` values that is up to `n - 1` tests of `n` reads, so the time is O(n²). It keeps only a few numbers, so the space is O(1). With 100,000 values that can be 10 billion reads, which is too slow.

## One pass with a running maximum

The 1 told us about three cuts at once. The left part always holds the first value, the 4. Any cut before the 1 leaves that 4 on the left and the 1 on the right. All of those cuts fail, with no need to measure them.

**A value smaller than the left part's largest must join the left part.** A value that isn't smaller can stay on the right.

So walk the array once and keep the shortest left part that no value has spoiled yet. The code calls its largest value `left_max`. When a value falls below `left_max`, move the cut to just after that value.

Moving the cut can take in more than one value. In the example, the 7 stays on the right at first. Then the 1 forces its way in, and the 7 comes with it. The left part's largest is now 7.

That is why the walk keeps a second number, `running_max`, the largest value seen so far. When the cut moves, everything seen is on the left, so `left_max` becomes `running_max`.

The picture below walks the same array. The short brace covers the left part, and the long one covers everything read. Watch what happens to `left_max` when the walk reaches the 1.

<figure data-figure="walk"></figure>

A largest value kept up to date during a walk is called a running maximum.

### Why it is right

A cut is crossed out only when a value proves it wrong. So no good cut is ever skipped. At the end, every value to the right of the cut was checked and found to be at least `left_max`. The cut is good, and every shorter one has failed.

### Near misses

- **Cutting at the first value that is no smaller than those before it.** On `[3, 1, 4, 0, 6, 9]` that cuts before the 4 and returns 2. The 0 comes later, so the answer is 4.
- **Keeping one maximum for both jobs.** On `[6, 2, 0, 9, 8]` the 9 stays on the right, but it raises the only maximum. The 8 then seems to belong on the left, and the code returns 5. The answer is 3.
- **Moving the cut for an equal value.** On `[4, 4, 4, 4, 4]` that returns 5, which leaves the right part empty. The answer is 1.

### Cost

Each value is read once, with constant work, so the time is O(n). The walk keeps two maximums and the cut, so the space is O(1).

Another O(n) way fills an array first with the smallest value from each position to the end. Then one walk compares the largest so far with that array. It is just as correct, but it needs O(n) space.
