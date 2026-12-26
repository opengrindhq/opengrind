## Take the smallest numbers first

Many different subsequences may fit under a limit, and we need the longest. A list of 1000 numbers has far too many to try.

But only two things about a subsequence matter here: how many numbers it has, and their sum. The order never changes a sum. So any group of numbers will do: put back in their original order, they are a subsequence.

Which group should we take? A smaller number counts just as much as a larger one, and leaves more room under the limit. So sort the numbers and add them from the smallest up. Stop at the first one that goes over. Taking the best choice at each step like this is called a greedy method.

The picture below runs it on the first example. Watch the numbers as given: the green ones, read left to right, are the subsequence.

<figure data-figure="smallest-first"></figure>

It is correct because the `k` smallest numbers have the least sum any `k` numbers can have. When they go over the limit, every other group of `k` does too.

Sorting takes O(n log n) time for `n` numbers. Each of the `m` limits may then add up all `n` of them. That is O(n log n + m · n) time in all, and O(n) space for the sorted copy.

This is fast enough for 1000 of each. But each limit starts adding from 0 again, and gets the same totals as the limit before it.

## Add up once, then search the totals

The totals don't depend on the limit. So work them out once, before looking at any limit: the smallest number, the 2 smallest together, the 3 smallest, and so on. These running totals are called prefix sums.

The picture below builds them for the third example. Each new total is the least that many numbers can add up to.

<figure data-figure="least-totals"></figure>

Now a limit asks one question: how many of these totals are at most the limit? Every number is positive, so the totals only grow. The ones that fit are together at the front.

So test the middle total.

- If it fits, that many numbers fit. No shorter length can be the longest.
- If it is over, that many numbers don't fit, and no longer length does.

Either way, about half the lengths are gone. Repeating this until one length is left is called binary search. The picture below runs it for each limit, with the lengths still possible in the lower row.

<figure data-figure="search"></figure>

### Why it's correct

`lo` numbers always fit, and more than `hi` never do. Each look keeps both of these true, and at least one length goes. When `lo` and `hi` meet, that length is the answer.

`lo` starts at 0, since keeping nothing always fits. The limit 1 in the picture ends there.

### Three traps

**A sum equal to the limit.** At most the limit includes the limit itself, so the test is `<=`. On `strict-less-trap`, 2 + 4 is exactly 6. Using `<` returns 1 instead of 2.

**An index is not a count.** Indexes start at 0, so the total at index `mid` holds `mid + 1` numbers. When it fits, `lo` moves to `mid + 1`.

**Numbers that aren't side by side.** A subsequence can skip numbers. Looking only at neighbours fails `typical-mix`: for limit 12 it finds 3 numbers, but 1, 2, 3 and 5 make 4.

### Cost

Sorting takes O(n log n) time, and adding up takes O(n). Each of the `m` limits takes O(log n), which is at most 10 looks for 1000 numbers. The total is O((n + m) log n) time. The sorted copy and the totals take O(n) space.
