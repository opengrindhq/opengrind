def length_of_l_i_s(nums, k):
    size = 1 << 17  # leaves cover the values 0 to 131071, enough for 1 to 100000
    tree = [0] * (2 * size)  # tree[node] is the best length stored in its range of values
    best = 0
    for v in nums:
        # Best length ending at a value from v - k up to v - 1 (half-open range [lo, hi)).
        lo, hi = max(v - k, 0) + size, v + size
        found = 0
        while lo < hi:
            if lo & 1:
                found = max(found, tree[lo])
                lo += 1
            if hi & 1:
                hi -= 1
                found = max(found, tree[hi])
            lo >>= 1
            hi >>= 1
        length = found + 1
        best = max(best, length)
        pos = v + size
        while pos and tree[pos] < length:
            tree[pos] = length
            pos >>= 1
    return best
