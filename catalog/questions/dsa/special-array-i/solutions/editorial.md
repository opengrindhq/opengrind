## Build a parity list, then compare neighbours

The rule is about neighbours only, but it is tempting to look for a pattern over the whole array. Forget the pattern and take one pair at a time.

Call a neighbouring pair **bad** when both numbers are even or both are odd. The array is special when it has no bad pair. Whether a number is even or odd is called its **parity**.

The simplest way writes every parity down first. Divide each number by two and keep the remainder: 0 for even, 1 for odd. Then compare each remainder with the one before it. Two equal remainders are a bad pair.

The picture below runs this on `[5, 8, 3, 6]`. Watch the row of pairs fill with green.

<figure data-figure="remainders"></figure>

Every number is read once to make the list, and every pair is compared at most once. The time is O(n) for `n` numbers. The list of remainders is as long as the array, so the space is O(n).

## Test each neighbouring pair in place

The list is used only to compare two neighbours, and both numbers are already in the array. So we can test each pair where it stands and store nothing. That doesn't make the time any better. It saves the extra list.

One sum is enough for the test. **The sum of two numbers is odd exactly when one is even and the other is odd.** The picture below shows why. Look for a counter left alone in its box.

<figure data-figure="leftovers"></figure>

So walk from the second number to the end, and add each number to the one before it. An even sum is a bad pair, and the answer is `false` at once. If the walk ends without one, the answer is `true`.

The next picture runs this on `[9, 4, 4, 1]`. The first pair is fine, and the second one isn't.

<figure data-figure="sums"></figure>

### Why it's correct

The walk tests every neighbouring pair, and the sum never misjudges one. So reaching the end means no pair is bad. Stopping early is safe too, because one bad pair already breaks the rule.

An array with one number has no pairs. The loop never starts, and the answer is `true` with no special case.

### The traps

Testing only the first pair fails on `[2, 1, 4, 6]`. The first two pairs are fine, but `4 + 6 = 10` is even, so the last pair is bad.

The other trap is to expect even, odd, even from the first number on. The picture below shows it on `[1, 2, 3]`.

<figure data-figure="odd-start"></figure>

### Cost

Each pair takes one addition and one remainder, and there are `n - 1` pairs. The time is O(n). Any pair could be the bad one, so no method can skip numbers and always be right. Only a few variables are kept, so the space is O(1).
