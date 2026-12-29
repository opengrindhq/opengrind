def min_max_spread(photos: list[int], k: int) -> int:
    a = sorted(photos)
    n = len(a)
    INF = float("inf")
    # best[j]: the smallest error when the first j sorted photos are split. INF while they are too few for a group.
    best = [0] + [INF] * (k - 1)
    for i in range(k, n + 1):
        # the last photo of the last group, and the latest start that leaves k photos in it
        newest, last = a[i - 1], i - k
        spread = [INF] * (last + 1)  # spread[j]: the error of the last group, if it starts at photo j
        score = [INF] * (last + 1)  # score[j]: the error of the whole split
        for j in range(last + 1):
            if best[j] < INF:
                spread[j] = newest - a[j]
                score[j] = max(best[j], spread[j])
        best.append(min(score))
    return best[n]
