## Try each target from the bottom up

Units can only move left. A tall value may be able to shed units, but only onto the values before it. So how low can the top go?

Call the value we aim for the target: no value may end above it. We need a way to check one target.

Look at a leading group, the first few values of the array. Moves inside the group keep its total. Moves from the right add to it. No move takes a unit out. So the first `k` values fit under a target only if their total is at most `target × k`.

A target works when every leading group passes that check. The last picture on this page shows why passing is enough. Try 0, then 1, then 2, and stop at the first that works. The picture below does this on the fourth example, `[2, 6, 5, 0, 1, 9]`. The top of the blue band is the target. Orange is the first group that doesn't fit under it.

<figure data-figure="try-targets"></figure>

This is correct, because every lower target was tried first. But the answer can be a billion, and a check may read all `n` values. That is O(n × answer) time and O(1) space.

## Binary search on the target

A higher target gives every group more room. So if one target works, every higher target works too. If one fails, every lower one fails as well.

That means one check in the middle settles a whole side. Keep the answer between `low` and `high`. Start `low` at 0 and `high` at the largest value, which works with no moves at all.

<figure data-figure="halve-targets"></figure>

This is called binary search on the answer. A target is crossed out only if it fails, or if a lower one works, so the answer is never lost.

A range of a billion targets needs about 30 checks. That is O(n log(max(nums))) time and O(1) space.

## Rounded-up averages of the leading groups

The search guesses a target and asks each group whether it fits. We can ask each group directly: what is the lowest level you need?

<figure data-figure="closed-group"></figure>

A group's lowest level is its average, rounded up. The answer can't be below the level of any group, so take the highest. The picture below adds one value to the group at a time. The blue band is the level each group forces. Watch it fall after the third value, while `best` stays.

<figure data-figure="leading-groups"></figure>

The running total is called a prefix sum, and each level is a prefix average, rounded up.

### Why that level is enough

We know the answer can't be lower than `best`. Now show that `best` can be reached. Go from right to left, and let each value push whatever it holds above `best` one place left.

<figure data-figure="push-left"></figure>

Only the first value could still end too high, since it has nowhere to push. Suppose it did. Take the leading group up to the value where that run of pushes began. Nothing came in from outside it, and every value after the first now sits at exactly `best`.

So that group would hold more than `best` for each of its values. But `best` is at least every group's average, so this can't happen.

### Traps

- **The whole array's average.** In `front-heavy-trap`, `[9, 0, 0, 1]`, it gives 3. The first value can never drop below 9.
- **Rounding down.** In `pair-floor-trap`, `[1, 2]`, it gives 1. Two values at most 1 can't hold 3 units, so the answer is 2.
- **A 32-bit total.** A hundred thousand values of a billion add up to 100 trillion. Use a 64-bit total in C++ and Java.

### Cost

One pass adds each value to the total and does one division, so this is O(n) time. Only the total and the best level are kept, so it is O(1) space.
