def count_pairs_by_distance(n, x, y):
    a, b = min(x, y), max(x, y)
    if a == b:
        return [2 * (n - k) for k in range(1, n + 1)]
    ring, left, right = b - a + 1, a - 1, n - b
    half = ring // 2
    pairs = [0] * (n + 4)
    around = [0] * (half + 1)

    # Two ring houses. Going once round meets each pair from both of its ends.
    for gap in range(1, half + 1):
        around[gap] = 2 if 2 * gap < ring else 1
        found = ring * around[gap] // 2
        pairs[gap] += found

    for size in [left, right]:
        # The tail's houses with the ring end it hangs from, then with each other.
        for d in range(1, size + 1):
            pairs[d] += 1
        for d in range(1, size):
            pairs[d] += size - d
        # The tail's houses with the ring houses t streets round from that end.
        changes, added = [0] * (n + 4), [0] * (n + 4)
        for t in range(1, half + 1):
            first, last = t + 1, t + size
            changes[first] += around[t]
            changes[last + 1] -= around[t]
        for k in range(1, n + 1):
            added[k] = added[k - 1] + changes[k]
            pairs[k] += added[k]

    # One house in each tail, with the extra street between them.
    jumps = [0] * (n + 4)
    for back in range(1, left + 1):
        near, far = back + 1 + 1, back + 1 + right
        jumps[near] += 1
        jumps[far + 1] -= 1
    crossing = [0] * (n + 4)
    for k in range(1, n + 1):
        crossing[k] = crossing[k - 1] + jumps[k]
        pairs[k] += crossing[k]

    return [2 * pairs[k] for k in range(1, n + 1)]
