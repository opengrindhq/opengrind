def count_house_placements(n):
    # Wrong on purpose: each side's count is reduced as it builds, but the final square is not.
    prev, cur = 1, 2
    for _ in range(n - 1):
        prev, cur = cur, (prev + cur) % 1000000007
    return cur * cur
