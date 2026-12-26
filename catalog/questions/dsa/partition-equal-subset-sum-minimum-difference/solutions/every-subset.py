def min_subset_difference(arr: list[int]) -> int:
    n = len(arr)
    total = sum(arr)
    best = total
    for mask in range(1 << n):
        # Bit i of the mask says whether element i goes in this group.
        group = 0
        for i in range(n):
            if mask >> i & 1:
                group += arr[i]
        other = total - group
        gap = abs(other - group)
        best = min(best, gap)
    return best
