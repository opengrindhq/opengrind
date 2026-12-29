def max_partition_factor(xs: list[int], ys: list[int]) -> int:
    n = len(xs)
    best = 0
    # Point 0 stays in group 0: swapping the two groups' names gives the same split.
    # Bit i of the mask says which group point i + 1 is in. Mask 0 would leave group 1 empty.
    for mask in range(1, 1 << (n - 1)):
        group = [0] + [(mask >> i) & 1 for i in range(n - 1)]
        # The distance of every two points that share a group, with the two points.
        shared = [(abs(xs[a] - xs[b]) + abs(ys[a] - ys[b]), a, b)
                  for a in range(n) for b in range(a + 1, n) if group[a] == group[b]]
        # With two points there is no such pair, and the factor is 0.
        factor, a, b = min(shared, default=(0, 0, 0))
        best = max(best, factor)
    return best
