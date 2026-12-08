def max_sum_after_partitioning(arr: list[int], k: int) -> int:
    n = len(arr)
    best = [0] * (n + 1)
    for i in range(1, n + 1):
        for length in range(1, min(k, i) + 1):
            # Find the largest value in the last `length` elements by scanning them again each time.
            biggest = 0
            for t in range(i - length, i):
                if arr[t] > biggest:
                    biggest = arr[t]
            best[i] = max(best[i], best[i - length] + biggest * length)
    return best[n]
