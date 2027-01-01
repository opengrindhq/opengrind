def count_valid_pairs(arr: list[int], k: int, x: int) -> int:
    total = 0
    n = len(arr)
    for i in range(n - 1):
        for j in range(i + 1, n):
            lo, hi = arr[i], arr[j]
            if lo <= hi:
                inside = 0
                for v in arr:
                    if lo <= v <= hi and v % x == 0:
                        inside += 1
                if inside == k:
                    total += 1
    return total
