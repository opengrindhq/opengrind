## Sort by day1 and take the earliest allowed day

Each work has only two days to pick from. But the day you pick for one work can block a day that a later work wanted.

We could try every way to pick. That is correct, but each work doubles the count, so `n` works make 2ⁿ ways. Thirty works already make about a billion. We need to settle each work once and never come back to it.

Take the works in order of `day1`. The days given can't go backwards, so the next work cares about one thing only: the last day given. Call it `prev`. The picture below compares the two choices for the first work of the first example.

<figure data-figure="days-left"></figure>

Any day that is open after a later choice is also open after an earlier one. So give each work the earliest day it can take. That is `day2` when it isn't before `prev`, and `day1` otherwise.

The picture below runs this on the fourth example. Each row is a work, and each column is a day. Watch the green cells: they step to the right and never back.

<figure data-figure="walk"></figure>

Making the choice that looks best now, and never going back, is called a greedy algorithm.

### Why day1 is always open

When `day2` is closed, we take `day1` without checking it. That is safe because of the sort. Every work before this one has a `day1` no larger than this one's, and no work is given a day after its own `day1`. So `prev` can't be past this `day1`.

### Works with the same day1

Works that share a `day1` may go in either order, so we must choose the order too. The picture below leaves two of them in input order and goes wrong.

<figure data-figure="tie-order"></figure>

So break ties by the smaller `day2`. There are two cases:

- Every `day2` in the group is open. Going from smallest to largest uses them all, and the group ends on its largest `day2`. No order can end sooner, because the work with that `day2` has no earlier day.
- Some `day2` in the group is closed. That work must take the shared `day1`, so the group ends there in any order.

### Cost

Sorting takes O(n log n) time. The pass after it does constant work for each work, so the sort decides the total. The sorted list of pairs takes O(n) space.
