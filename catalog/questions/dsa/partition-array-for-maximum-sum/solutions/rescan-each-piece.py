def max_sum_after_partitioning(arr: list[int], k: int) -> int:
    n = len(arr)
    best = [0] * (n + 1)  # best[i]: the largest total for the first i elements
    for i in range(1, n + 1):
        for length in range(1, min(k, i) + 1):
            start = i - length
            # Find the piece's largest value by reading all of it again.
            biggest = 0
            for t in range(start, i):
                if arr[t] > biggest:
                    biggest = arr[t]
            piece = length * biggest
            before = best[start]
            total = before + piece
            best[i] = max(best[i], total)
    return best[n]
