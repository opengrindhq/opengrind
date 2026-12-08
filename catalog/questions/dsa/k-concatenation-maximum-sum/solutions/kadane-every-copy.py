def k_concatenation_max_sum(arr: list[int], k: int) -> int:
    n = len(arr)
    best = current = 0
    for i in range(n * k):
        current = max(0, current + arr[i % n])
        best = max(best, current)
    return best % (10**9 + 7)
