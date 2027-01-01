## Play every round

One round is easy: find the largest value, then subtract every value from it. What's hard is that `K` can be a billion.

Start by doing exactly what the question says. Take `arr = [2, 7, 4, 3]` and `K = 4`. The picture below plays the four rounds. Each pile is one value. Orange is the value before the round, and blue is its gap up to the largest. The gap is what the value becomes.

Watch the blue part turn orange in the next step. From the third round on, compare the new row with the row two above it.

<figure data-figure="every-round"></figure>

This is correct, but each round passes over the whole list. With 10,000 values and a billion rounds, that is 10 trillion subtractions. The time is O(N × K). The space is O(N) for the list.

Most of that work brings back a list we have already seen.

## Use the parity of K

From the third round on, every round undoes the one before it.

Here is why. The first round turns the largest value into 0, and nothing goes below 0. In the next round, that 0 turns into the largest value, call it `L`. The old `L` turns into 0. So every round after the first uses the same largest, `L`.

Two rounds with the same largest cancel: `L - (L - x) = x`. In the picture above, orange and blue simply swap places.

So after the first round, only two lists take turns. Whether `K` is odd or even, its parity, says which one we end on.

### When K is odd

Cancel the rounds after the first in pairs. Only the first round is left. Each value becomes `largest - x`, using the largest value of the starting list.

The picture below does this for the same list with `K = 3`. The crossed-out rows are rounds we never play.

<figure data-figure="odd-rounds"></figure>

### When K is even

Now the first two rounds are left. The first makes each value `largest - x`. The smallest starting value has the biggest gap, so the new largest is `largest - smallest`.

The second round subtracts from that: `(largest - smallest) - (largest - x) = x - smallest`. The largest drops out. Each value ends at its height above the smallest.

<figure data-figure="even-rounds"></figure>

### The two traps

An even `K` doesn't bring back the starting list. The first two rounds use different largest values, so they don't cancel. On `arr = [1, 4]` with `K = 2`, the answer is `[0, 3]`, not `[1, 4]`.

`K = 0` is even too, but no round runs, so nothing moves down. On `arr = [2, 9, 2, 9]` the answer is the same list. Using `x - smallest` there would return `[0, 7, 0, 7]`. So check for 0 first.

### Cost

One pass finds the largest and smallest values, and one more does the subtractions. That is O(N) time, however big `K` is. The returned list takes O(N) space.
