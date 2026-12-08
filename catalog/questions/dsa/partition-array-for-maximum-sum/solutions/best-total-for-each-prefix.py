def max_sum_after_partitioning(arr: list[int], k: int) -> int:
    n = len(arr)
    best = [0] * (n + 1)  # best[i]: the largest total for the first i elements
    for i in range(1, n + 1):
        biggest = 0
        # The last piece ends at i. Grow it one element to the left at a time.
        for length in range(1, min(k, i) + 1):
            biggest = max(biggest, arr[i - length])
            best[i] = max(best[i], best[i - length] + biggest * length)
    return best[n]
