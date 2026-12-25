## Check each block

One bad step anywhere in a block spoils it. So it isn't enough to look at a block's ends: every pair of neighbours inside it matters.

The simplest way is to check them all. Take each block in turn and read it from the left. If a value is not exactly one more than the value before it, the block scores `-1` and we stop reading it. If every step is good, the values climb all the way, so the last one is the largest. That is the score.

The picture below does this for the first example, where `k` is 3. Watch the 4: the step down from 10 spoils two blocks, and it is compared twice.

<figure data-figure="every-block"></figure>

It is correct, because every block is checked against the rule itself. A block has `k - 1` pairs, so the time is O(n·k). Only a few numbers are kept beyond the answer, so the extra space is O(1).

With at most 500 values this is fast enough. On a much longer list, comparing the same pairs again would add up.

## Count steps up as you go

Two blocks that start side by side share almost all their pairs. Only one pair is new. So we want to compare each pair once and remember what the earlier ones told us.

One number is enough. Call it the run: how many values in a row, up to this one, each go up by exactly one. If the new value is one more than the value before it, the run grows by 1. If not, the run starts again at 1, because the new value is a run by itself.

**A block is good exactly when the run at its last value is at least `k`.** Then the run covers the whole block, and the score is that last value.

The picture below walks the first example. Orange is the run, and blue is the block that ends here. Watch whether orange covers all of blue.

<figure data-figure="one-walk"></figure>

Moving a block of fixed size along a list is called a sliding window. Here the run replaces the window: we never go back to read the block again.

### Why nothing is missed

Every block has one last value, and the walk visits each of them, from position `k - 1` on. A run of at least `k` there means every step in the block is good. A shorter run began inside the block, after its first value. The step into the run's first value was bad, and the block holds that step.

The test is "at least `k`", not "exactly `k`". In the next picture the run grows to 4 with blocks of 3, and the last block still scores.

<figure data-figure="longer-run"></figure>

When `k` is 1, the run is always long enough, so every value scores itself.

### The traps

**Letting equal neighbours through.** Two equal values are a step of 0, not 1. The picture below only checks that values never go down, on `[7, 7, 8, 9, 9, 10]` with blocks of 3. Three of its four scores are wrong.

<figure data-figure="equal-values"></figure>

**Accepting any climb.** In `[1, 3, 5, 7, 9, 11]` every step goes up, but by 2. Every block of 3 scores `-1`.

**Checking only the ends.** In `[1, 9, 3]` the last value is 2 more than the first, as in a good block of 3. The 9 between them spoils it, so the score is `-1`.

### Cost

The walk visits each value once and makes one comparison there. That is O(n) time, whatever `k` is. Beyond the answer it keeps only the run, so the extra space is O(1).
