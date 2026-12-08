def max_close_pair_sum(arr: list[int], k: int) -> int:
    s = sorted(arr)
    n = len(s)
    best = [0] * (n + 1)
    for i in range(1, n + 1):
        best[i] = best[i - 1]
        if i >= 2 and s[i - 1] - s[i - 2] < k:
            best[i] = max(best[i], best[i - 2] + s[i - 1] + s[i - 2])
    return best[n]
