def max_abs_val_expr(arr1: list[int], arr2: list[int]) -> int:
    n = len(arr1)
    best = 0
    for s1, s2 in ((1, 1), (1, -1), (-1, 1), (-1, -1)):
        scores = [s1 * arr1[i] + s2 * arr2[i] + i for i in range(n)]
        best = max(best, max(scores) - min(scores))
    return best
