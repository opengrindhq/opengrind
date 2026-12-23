## Count up, skipping listed numbers

The missing numbers are exactly the ones we aren't given. The list shows what is there, not what is absent.

The simplest way is to visit every number. Put the entries in a set, a collection that answers "is this number here?" at once. Then walk up from 1. Skip a number that is in the set, and count one that isn't. The number that brings the count to `k` is the answer.

The picture below walks `arr = [2, 3, 5, 8, 9, 10]` with `k = 4`.

<figure data-figure="count-up"></figure>

This is correct, because no missing number is passed over. The walk visits at most `n + k` numbers, where `n` is the length of the list. Each one is either listed or counted. So it takes O(n + k) time, and O(n) space for the set.

It never uses the order of the list, though. We can do much better with it.

## Search for the gap

One entry can tell us how many numbers are missing below it. There are `arr[i]` numbers from 1 to `arr[i]`. Of those, `i + 1` are listed: the entry itself and the `i` entries before it. The rest are missing.

So `arr[i] - (i + 1)` numbers are missing below `arr[i]`. The picture below counts them for the entry 8.

<figure data-figure="count-below"></figure>

Now do that for every entry. The next entry is at least 1 larger, and its place is exactly 1 further. So the count can rise or stay level, but never drop.

<figure data-figure="one-split"></figure>

We want the place where the count first reaches `k`. Look at the entry in the middle:

- If its count is less than `k`, the answer is above it. That entry and everything before it are ruled out.
- Otherwise the answer is below it. This entry may be the first to reach `k`, but no later one can be.

Either way, about half of the entries go. This is binary search. Watch the numbers under the list: one count crosses out a whole stretch of them.

<figure data-figure="halve"></figure>

### From the position to the answer

The search ends with `lo` entries before the answer. Up to the answer there are `k` missing numbers and those `lo` listed ones. Every number is one or the other, so the answer is `k + lo`.

<figure data-figure="add-back"></figure>

Sometimes no entry reaches `k`. In the third example, `arr = [10]` and `k = 10`, but only 9 numbers are missing below 10. That is why `hi` starts just past the last entry. Then `lo` ends at the list's length, 1, and the answer is `10 + 1 = 11`.

### Two traps

Adding the whole length of the list to `k` counts entries that lie above the answer. On `arr = [2, 3, 9, 15]` with `k = 6`, that gives 10. Only 2 and 3 lie below the answer, so it is 8.

Counting only the gaps between entries forgets the numbers before the first one. On `arr = [5, 6, 7]` with `k = 2`, the answer is 2, before the list even starts.

### Cost

Each step halves the entries left, so the search takes O(log n) time. A list of 1,000 entries needs at most 10 counts. Only a few variables are kept, so it uses O(1) space.
