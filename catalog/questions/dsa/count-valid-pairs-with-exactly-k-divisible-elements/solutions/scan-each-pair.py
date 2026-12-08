def count_valid_pairs(arr: list[int], k: int, x: int) -> int:
    total = 0
    n = len(arr)
    for i in range(n):
        for j in range(i + 1, n):
            if arr[i] <= arr[j]:
                lo, hi = arr[i], arr[j]
                inside = sum(1 for v in arr if lo <= v <= hi and v % x == 0)
                if inside == k:
                    total += 1
    return total
