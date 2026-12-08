def min_subset_difference(arr: list[int]) -> int:
    total = sum(arr)
    n = len(arr)
    best = total
    for mask in range(1 << n):
        s = 0
        for i in range(n):
            if mask >> i & 1:
                s += arr[i]
        best = min(best, abs(total - 2 * s))
    return best
