def k_increasing(arr: list[int], k: int) -> int:
    n = len(arr)
    best = [0] * n  # best[i]: the most values kept in i's chain, when arr[i] is the last one kept
    kept = 0
    for start in range(k):
        longest = 0
        for i in range(start, n, k):
            before = 0
            for j in range(start, i, k):
                if arr[j] <= arr[i] and best[j] > before:
                    before = best[j]
            best[i] = before + 1
            if before + 1 > longest:
                longest = before + 1
        kept += longest
    return n - kept
