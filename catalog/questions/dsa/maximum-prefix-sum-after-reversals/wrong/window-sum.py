def max_prefix_sum(a: list[int], k: int) -> int:
    # Wrong on purpose: only the best run of k neighbours, as a sliding window would find.
    s = sum(a[:k])
    best = s
    for i in range(k, len(a)):
        s += a[i] - a[i - k]
        best = max(best, s)
    return best
