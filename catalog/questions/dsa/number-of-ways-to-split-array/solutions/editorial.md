## Add both sides for every cut

Every cut splits the same list in two, but each one splits it in a different place. So each cut has its own pair of sums to compare.

The simplest way is to add up both sides each time. Try the cut after every position except the last. A cut after the last number would leave the right side empty.

The picture below does this on the third example. Watch the grid. It has a row for each cut, and every row fills up completely.

<figure data-figure="both-sides"></figure>

This is correct, because every cut is tested exactly as the statement says. But each of the `n - 1` cuts adds up all `n` numbers. For 100,000 numbers that is about 10 billion additions. The time is O(n²), which is too slow. The space is O(1).

## Running total of the left side

Look at two neighbouring rows of that grid. Only one number changed colour. When the cut moves one place, one number leaves the right side and joins the left. So the new left sum is the old one plus that number.

The right side is even easier. Every cut splits the same numbers, so `left + right` is always the total of the list. Add up the total once, and then `right = total - left` at every cut.

The picture below runs the same example. This time each row of the grid reads one number, and the rest stays grey.

<figure data-figure="running-left"></figure>

Keeping the sum of everything so far is called a prefix sum. We only need the latest one, so a single variable holds it. Some solutions write the test as `2 * left >= total`, which is the same comparison with `right` replaced.

### Why every cut is tested

It is tempting to stop at the first good cut and count every later cut as good. That works only when no number is negative. A negative number makes the left side smaller, and the right side grows by the same amount.

The picture below shows it on the fourth example.

<figure data-figure="good-then-bad"></figure>

The shortcut returns 4 here, but the answer is 3.

### Details that break it

- **Equal sides count.** The test is `>=`. On `[3, 1, 2]` the first cut leaves 3 and 3. With `>` the code returns 1, but the answer is 2.
- **The last position is not a cut.** On `[2, 9]` a loop that includes it compares 11 with 0 and returns 1. The answer is 0.
- **The sums are large.** One hundred thousand numbers of 100,000 add up to 10 billion. That doesn't fit in 32 bits, so C++ and Java need a 64-bit type.

### Cost

One pass finds the total and a second tests the cuts. Each step does constant work, so the time is O(n). Only the total, the two sums and the count are stored, so the space is O(1).
