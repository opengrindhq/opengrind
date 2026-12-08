def k_increasing(arr: list[int], k: int) -> int:
    kept = 0
    for start in range(k):
        chain = arr[start::k]
        best = [1] * len(chain)  # best[i] is the longest kept run that ends at chain[i]
        for i in range(len(chain)):
            for j in range(i):
                if chain[j] <= chain[i] and best[j] + 1 > best[i]:
                    best[i] = best[j] + 1
        kept += max(best, default=0)
    return len(arr) - kept
