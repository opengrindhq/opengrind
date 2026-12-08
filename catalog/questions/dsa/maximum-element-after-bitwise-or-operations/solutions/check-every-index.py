def max_after_or(a: list[int]) -> int:
    best = 0
    for i in range(len(a)):
        cur = 0
        for j in range(i % 2, i + 1, 2):
            cur |= a[j]
        best = max(best, cur)
    return best
