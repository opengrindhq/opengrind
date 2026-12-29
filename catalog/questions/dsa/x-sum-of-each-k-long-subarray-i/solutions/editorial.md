## Pick the kept values one at a time

Finding a window is easy. The hard part is choosing which `x` values in it to keep, because two values can appear equally often.

The most direct way is to follow the rule by hand. Go through the window and count the copies of each value. Keep the value with the most copies, or the bigger one on a tie. Then go through the window again for the next pick, skipping what is already kept.

The picture below does this on the first example, with `k = 4` and `x = 2`. Watch the row of copies: it is filled in again for every pick.

<figure data-figure="pick-rounds"></figure>

It is correct, because each pick is the most frequent value still left. But the counts don't change between two picks of the same window. We throw them away and work them out again.

Counting one value reads all `k` values, and one pick may count `k` of them. With up to `x` picks in each window, that is O((n − k + 1) · x · k²) time. The window, the copies and the kept values take O(k) space.

## Tally each window and rank the values

One walk over the window is enough to count every value. Keep the counts in a hash map, which stores a count under each value.

Then put the different values in order: more copies first, and the bigger value first on a tie. That one order settles every pick, so the first `x` places are the values to keep.

The picture below counts the two windows of the second example, where `x` is 1. In the first, a value wins by its copies. In the second, every count ties and size decides.

<figure data-figure="count-and-order"></figure>

The next picture runs the first example again, one window a step. Watch the last kept place: three times, two values tie for it.

<figure data-figure="every-window"></figure>

The sums are 12, 11, 11 and 13. Each window was counted once, however many values it keeps.

### Why it is correct

The order follows the statement's own rule for "more frequent". So every value past place `x` is less frequent than all `x` values before it. Each kept value is multiplied by its count, so every copy is added.

Three slips break it:

- **Leaving ties to chance.** Ordering by count alone leaves tied values in an order the rule does not set. In Python it is the order they were met. On `[20, 10, 30]` with `k = 3` and `x = 1`, that keeps 20, but the answer is 30.
- **Adding each kept value once.** In the first window of the first example, that gives 5 + 1 = 6. The answer is 12.
- **Always reading `x` places.** The window `[4, 4, 9]` has only two different values. With `x = 3`, stop after two places, and the answer is 17.

### Cost

There are `n − k + 1` windows. Counting one takes O(k) time, and sorting at most `k` different values takes O(k log k). The total is O((n − k + 1) · k log k) time. The counts and the order take O(k) space, apart from the answers.

With at most 50 numbers, that is plenty fast. Neighbouring windows share all but one value each, so a much longer list would call for updating the counts instead of starting again.
