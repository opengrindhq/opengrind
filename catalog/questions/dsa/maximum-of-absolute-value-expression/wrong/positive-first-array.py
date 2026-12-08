def max_abs_val_expr(arr1: list[int], arr2: list[int]) -> int:
    # Wrong on purpose: only the two sign choices that keep arr1 positive.
    n = len(arr1)
    best = 0
    for s2 in (1, -1):
        scores = [arr1[i] + s2 * arr2[i] + i for i in range(n)]
        best = max(best, max(scores) - min(scores))
    return best
