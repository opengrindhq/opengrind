## Sort, then build up from 1

You choose both the order and how far to lower each value. Trying every choice is hopeless, so take one freedom away first.

Keep the order fixed, and only lower. Go from left to right and call what the last value became the **top**. The next value `x` can be at most one more than the top, so its **limit** is `top + 1`. It can't be raised above itself either. So it becomes the smaller of the two:

`top = min(x, limit)`

The top starts at 0, which makes the first limit 1. The picture below does this to `arr = [5, 1, 9, 9]`, in the order given.

<figure data-figure="as-given"></figure>

This order reaches 3. The brute force does the same for every order and keeps the best. But `n` values have `n!` orders: 10 values already make 3,628,800. It can't finish for 100,000 values.

### Which order is best

The 1 could only ever be 1. Coming second, it used up a place without raising the top. A small value can take only the low heights. A larger one can take those and higher ones too. So the small ones should go first.

That means one order is enough: from smallest to largest. The picture below uses the same four values. Watch the green boxes form a staircase.

<figure data-figure="climb"></figure>

Taking the highest value allowed at each place is a greedy method. It is safe here because a higher top never hurts: it only raises the limit of the next value.

### Why nothing beats it

Suppose some list reaches a height `M`. It starts at 1 and rises by at most one at a time, so it holds every height from 1 to `M`. That takes `M` separate items of the list: one that is at least 1, one that is at least 2, and so on.

Now sort those `M` items. The first is at least 1, the second at least 2, the third at least 3. Our walk meets them in that order, so the first lifts the top to at least 1, the second to at least 2, and so on. The values in between never lower the top, because none is smaller than the one before it. So the walk reaches `M` too.

### Two traps

The answer is never more than the length, since each value raises the top by one at most. But it can be less. The picture below runs `[1, 1, 1, 100]`: the length is 4, and the answer is 2.

<figure data-figure="too-few"></figure>

The second trap is measuring from the old value. The limit must come from the top, which is what the value before became. It must not come from that value as given. The picture below makes this mistake on `[1, 5, 5]`.

<figure data-figure="old-value"></figure>

### Cost

Sorting takes O(n log n) time. The walk after it does constant work for each value, so it adds O(n). The total is O(n log n) time. The sorted copy takes O(n) space.
