def min_max_spread(photos: list[int], k: int) -> int:
    # Wrong on purpose: cut the sorted photos into blocks of exactly k, and the last block takes the rest.
    a = sorted(photos)
    n = len(a)
    starts = list(range(0, n - k + 1, k))
    worst = 0
    for idx, s in enumerate(starts):
        end = n if idx == len(starts) - 1 else s + k
        worst = max(worst, a[end - 1] - a[s])
    return worst
