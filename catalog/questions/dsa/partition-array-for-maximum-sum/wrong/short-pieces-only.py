def max_sum_after_partitioning(arr: list[int], k: int) -> int:
    # Wrong on purpose: pieces may only be shorter than k, so a full piece of k elements is never used.
    n = len(arr)
    best = [0] * (n + 1)
    for i in range(1, n + 1):
        for length in range(1, min(max(k - 1, 1), i) + 1):
            piece_max = max(arr[i - length:i])
            best[i] = max(best[i], best[i - length] + piece_max * length)
    return best[n]
