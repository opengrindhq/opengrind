def max_riders(low: list[int], high: list[int]) -> int:
    n = len(low)
    diff = [0] * (n + 1)
    for l, h in zip(low, high):
        if l > n - 1:
            continue
        diff[l] += 1
        diff[min(h, n - 1) + 1] -= 1
    cover = 0
    best = 0
    for v in range(n):
        cover += diff[v]
        if cover >= v + 1:
            best = v + 1
    return best
