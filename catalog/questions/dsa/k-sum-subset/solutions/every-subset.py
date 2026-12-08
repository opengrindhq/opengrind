def max_subset_sum(arr: list[int], k: int) -> int:
    best = 0
    n = len(arr)
    for mask in range(1 << n):
        total = 0
        for i in range(n):
            if mask >> i & 1:
                total += arr[i]
        if total <= k and total > best:
            best = total
    return best
