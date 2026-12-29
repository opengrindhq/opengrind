## Try every new a

You can raise `a`, raise `b`, or raise both, and it isn't clear which is cheapest.

So settle one of them first. Say the new `a` is fixed. Lay copies of it end to end until they reach `b`. The end of the last copy is the smallest multiple that isn't below `b`, so that is the new `b`. Then `x` is how much `a` was raised, and `y` is how far the copies go past `b`.

The number of copies is `b` divided by the new `a`, rounded up. In code that is `(b - 1) // new_a + 1`, with `//` rounding down.

How large can the new `a` get? At `b`, one copy is already enough. Anything larger only adds to both `x` and `y`. So try every value from `a` to `b`. If `a` is larger than `b` to begin with, leave it as it is.

The picture below does this for `a = 7` and `b = 17`. Watch the total while the number of copies stays the same.

<figure data-figure="every-raise"></figure>

No useful value is skipped, so the answer is right. But with `a = 1` and `b = 10^9` that is a billion values. The time is O(max(a, b)) and the space O(1), which is too slow.

## Jump over groups that need the same copies

Look at the grid again. From 9 to 16, the new `a` always needs 2 copies. Each time it grows by one, both copies grow by one, so `y` grows by 2. `x` grows by one as well. The total goes 3, 6, 9, and so on, never down.

Call the values that need the same number of copies a group. Within a group the total only climbs, so only the first value can be the best. The rest need no work at all.

To jump, we must know where a group ends. A new `a` still needs all its copies while one copy fewer falls short of `b`. The picture below finds the end of the first group, which needs 3 copies.

<figure data-figure="last-of-group"></figure>

So the last value of a group is `(b - 1) // (copies - 1)`. The next group starts one after it. When one copy is enough, every larger value is in the same group, so we stop there. The code treats that case apart, since `copies - 1` would be 0.

Now the grid again, with a jump after every test.

<figure data-figure="block-jump"></figure>

Three columns are worked out instead of eleven, and the answer is still 3.

### Why nothing is missed

Every new `a` from `a` to `b` is in exactly one group. We test the smallest value of each, and every other value in the group has a larger total.

Stopping at the first total that climbs is not enough. For `a = 17` and `b = 5000`, the first group's total is 15. The groups after it can go up and then down again, and the best total is 3. So every group's first value has to be tested.

The `- 1` in `(b - 1) // (copies - 1)` matters too. It keeps out a value whose copies land exactly on `b`. Take `a = 5` and `b = 7`, where 5 needs 2 copies. Without the `- 1`, the group seems to end at 7. The jump skips 7 and returns 3, but the answer is 2.

### Cost

Values up to √b make at most √b groups. A value above √b needs about √b copies at most, so those make about √b groups more. Each group takes constant work, so the time is O(√b). For `b = 10^9` that is at most about 63,000 steps. Only a few numbers are kept, so the space is O(1).
