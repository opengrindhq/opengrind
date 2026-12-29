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
            block = p + step
            if block <= m and tree[block] < k:
                # All of this block comes before the one we want: skip it whole.
                p = block
                k -= tree[block]
            step //= 2
        return p + 1

    best = float("inf")
    stored = 0
    for i in range(gap, len(nums)):
        ready = i - gap  # this position is now far enough away to pair with i
        add(pos_of[nums[ready]])
        stored += 1
        value = nums[i]
        at_or_below = count_upto(pos_of[value])
        if at_or_below > 0:
            below = vals[kth(at_or_below) - 1]
            down = value - below
            best = min(best, down)
        if at_or_below < stored:
            above = vals[kth(at_or_below + 1) - 1]
            up = above - value
            best = min(best, up)
    return int(best)
