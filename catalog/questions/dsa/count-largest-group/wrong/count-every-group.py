def count_largest_group(n: int) -> int:
    # Wrong on purpose: counts every group that exists, not only the groups tied for the largest size.
    sizes = [0] * 40
    for x in range(1, n + 1):
        total, rest = 0, x
        while rest > 0:
            total += rest % 10
            rest //= 10
        sizes[total] += 1
    return sum(1 for size in sizes if size > 0)
