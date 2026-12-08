def max_abs_val_expr(arr1: list[int], arr2: list[int]) -> int:
    n = len(arr1)
    best = 0
    for i in range(n):
        for j in range(n):
            total = abs(arr1[i] - arr1[j]) + abs(arr2[i] - arr2[j]) + abs(i - j)
            best = max(best, total)
    return best
