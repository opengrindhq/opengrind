## Count up from the smallest

Many numbers have the right digit sum, and we want the smallest one. For three digits that add up to 20, `992` and `299` both work, but one is far larger.

The simplest way is to try the numbers in order. Start at the smallest `n`-digit number, a 1 followed by zeros. Add up its digits. If they don't make `k`, add one and check again.

The picture below runs this for four digits that add up to 5.

<figure data-figure="count-up"></figure>

The first number that passes is the smallest, because every smaller one has failed. But there are 9 × 10ⁿ⁻¹ numbers with `n` digits, and each check reads `n` digits. That is O(n · 10ⁿ) time and O(n) space. With `n` up to 5,000, it would never finish.

## Fill from the right

When two numbers have the same length, the first digit where they differ decides which is smaller. The digits further right don't matter then. So we want each digit on the left to be as small as it can be, starting with the first.

### The first digit

The first digit can't be 0. It also can't be too small, because the other digits have a limit. Each of them is at most 9, so together they add at most `9 × (n - 1)`. The first digit must cover the rest of `k`, and must be at least 1:

`first = max(1, k - 9 × (n - 1))`

The picture below works this out for three digits that add up to 20. Watch the row of the grid that falls short.

<figure data-figure="first-digit"></figure>

### The other digits

Now the sum that is left has to go into the other positions. Put as much as possible at the right end, where a large digit does the least harm. Give the last position up to 9, then the one before it, until nothing is left. The positions we never need stay 0.

The picture below does this for six digits that add up to 30. The bottom row shows how much is left over after each position is filled.

<figure data-figure="fill"></figure>

### Why this is the smallest

Take any other number with `n` digits and the same sum, and find the first digit where it differs from ours. If that is the first digit, ours is the smallest first digit that can still reach `k`, so the other one is larger.

If it is a later digit, look at ours there. If it is 0, the other number's digit can only be larger. If it is above 0, every position after it in our number holds a 9. With a smaller digit there, the other number would fall short of `k`. So the other digit is larger either way, and so is the number. Making the best choice at each position and never undoing it is called a greedy method.

### When no number works

The digits add up to at least 1, from the first digit, and at most `9 × n`, when all are 9s. For `k` outside that range the answer is `"-1"`. Every `k` inside it has an answer.

### The zero in front

A near miss fills every position from the right, the first one included. The picture below runs that for `n = 3` and `k = 1`.

<figure data-figure="zero-front"></figure>

It returns `001`, which is not a three-digit number. The answer is `100`. That is why the first digit is set before the filling starts.

### Cost

Each position is filled once, so this is O(n) time. The digits take O(n) space.
