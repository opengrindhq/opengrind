## Check 1, 2, 3 in turn

The answer is a number that isn't in the list, so no position points at it. The simplest way is to look for 1, then 2, then 3, and stop at the first number we can't find.

The picture below has a row for each number and a column for each value of the list. Watch how each new number starts again from the left.

<figure data-figure="look-for-each"></figure>

The grid stops at 7 for a reason. A list of `n` values can't hold all `n + 1` numbers from 1 to `n + 1`, so one of them is missing. **The answer is never more than `n + 1`.**

Each number can take a look at every value. That is O(n²) time and O(1) space. A list of 1 to 100,000 in order needs about 5 billion looks.

## Sort, then walk through the values

The looks repeat because the list has no order. Sort it, and one walk is enough: the numbers we want now arrive in order.

Wait for 1. When it comes, wait for 2, and so on. A smaller value is no help, so skip it. The first larger value proves that the number we are waiting for won't come.

<figure data-figure="sorted-walk"></figure>

If the values run out first, the number we are waiting for is still the answer. On `[3, 1, 2]` that is 4.

Sorting takes O(n log n) time, more than the question allows. The walk needs O(1) space, on top of what the sort uses.

## Put the positives in a set

We never needed the order, only a quick answer to "is this number here?". A set answers that in one lookup.

<figure data-figure="ask-the-set"></figure>

Building the set is one pass, and there are at most `n + 1` lookups. That is O(n) time. But the set can hold every value, so it takes O(n) space. The question allows only O(1).

## Place each value in its own place

Only the numbers from 1 to `n` need remembering, and the list has exactly `n` positions. So the list can be its own set: **keep each value `v` from 1 to `n` at index `v - 1`.** Call that index its home. Any other value has no home, and we leave it alone.

To send a value home, swap it with whatever is there. The value that comes back may have a home too, so look at it before moving on. Swapping values straight to their own index is called cyclic sort.

In the picture below, green marks the values that are home. Watch step 1: a swap brings back a 5, and step 2 sends that home too.

<figure data-figure="send-home"></figure>

Now walk the list once more. The first index that doesn't hold its own value gives the answer.

<figure data-figure="first-wrong-home"></figure>

If every index is right, the list holds 1 to `n`, and the answer is `n + 1`.

### Why it's correct

We leave a value behind only when it has no home, or when its home already holds the same number. So after the first loop, every number from 1 to `n` that is in the list sits at its home. A wrong value at index `j` means `j + 1` isn't in the list at all.

The second check, for a home that already holds the number, matters for repeats. Without it, two equal values would swap forever.

The near-miss is to swap once at each index and always move on. The picture below runs it on `[4, 3, 1]`.

<figure data-figure="one-swap-only"></figure>

### Cost

A loop inside a loop would worry us, but count the steps. Each one either moves `i` on or puts a value home for good. There are `n` of the first and at most `n` of the second. The last walk adds `n` more. That is O(n) time, and a few variables make O(1) extra space.
