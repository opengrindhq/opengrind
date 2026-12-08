def min_absolute_difference(nums: list[int], x: int) -> int:
    gap = max(x, 1)  # a position never pairs with itself
    vals = sorted(set(nums))
    m = len(vals)
    pos_of = {v: i + 1 for i, v in enumerate(vals)}
    # A Fenwick tree counts the stored values by their position in vals.
    tree = [0] * (m + 1)
    top = 1
    while top * 2 <= m:
        top *= 2

    def add(p: int) -> None:
        while p <= m:
            tree[p] += 1
            p += p & -p

    def count_upto(p: int) -> int:
        total = 0
        while p > 0:
            total += tree[p]
            p -= p & -p
        return total

    def kth(k: int) -> int:
        # Position of the k-th smallest stored value.
        p = 0
        step = top
        while step:
            if p + step <= m and tree[p + step] < k:
                p += step
                k -= tree[p]
            step //= 2
        return p + 1

    best = float("inf")
    stored = 0
    for i in range(gap, len(nums)):
        # nums[i - gap] has just become far enough from nums[i] to pair with it.
        add(pos_of[nums[i - gap]])
        stored += 1
        value = nums[i]
        q = pos_of[value]
        at_or_below = count_upto(q)
        if at_or_below:
            best = min(best, value - vals[kth(at_or_below) - 1])
        if at_or_below < stored:
            best = min(best, vals[kth(at_or_below + 1) - 1] - value)
    return int(best)
