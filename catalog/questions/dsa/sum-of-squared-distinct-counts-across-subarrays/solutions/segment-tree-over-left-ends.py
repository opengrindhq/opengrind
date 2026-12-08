def sum_counts(nums: list[int]) -> int:
    # Leaf i holds the distinct count of the subarray from left end i to the current right end. A node keeps the
    # sum of its leaves' counts (s1) and of their squares (s2), with its own pending add counted in; add[node]
    # is that pending add. Positions after the right end stay at 0, so the root's s2 is the total for this end.
    n = len(nums)
    size = 1
    while size < n:
        size *= 2
    length = [1] * (2 * size)
    for v in range(size - 1, 0, -1):
        length[v] = 2 * length[2 * v]
    add = [0] * (2 * size)
    s1 = [0] * (2 * size)
    s2 = [0] * (2 * size)
    last = {}
    total = 0
    for r, value in enumerate(nums):
        # Left ends after the previous copy of this value gain one new distinct value.
        start = last.get(value, -1) + 1
        last[value] = r
        lo, hi = start + size, r + size + 1
        left_leaf, right_leaf = lo, hi - 1
        while lo < hi:
            if lo & 1:
                s2[lo] += 2 * s1[lo] + length[lo]
                s1[lo] += length[lo]
                add[lo] += 1
                lo += 1
            if hi & 1:
                hi -= 1
                s2[hi] += 2 * s1[hi] + length[hi]
                s1[hi] += length[hi]
                add[hi] += 1
            lo >>= 1
            hi >>= 1
        # Recompute the ancestors of the two ends of the range.
        v, w = left_leaf >> 1, right_leaf >> 1
        while v:
            for node in ((v,) if v == w else (v, w)):
                c = s1[2 * node] + s1[2 * node + 1]
                a = add[node]
                s1[node] = a * length[node] + c
                s2[node] = a * a * length[node] + 2 * a * c + s2[2 * node] + s2[2 * node + 1]
            v >>= 1
            w >>= 1
        total += s2[1]
    return total % (10 ** 9 + 7)
