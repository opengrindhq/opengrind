def min_operations(s1: str, s2: str, x: int) -> int:
    # Wrong on purpose: charges x for each difference left over, as if one costly flip fixed only one of them.
    diffs = [i for i in range(len(s1)) if s1[i] != s2[i]]
    k = len(diffs)
    if k % 2:
        return -1
    best = [0] * (k + 1)
    for j in range(2, k + 1):
        gain = 2 * x - (diffs[j - 1] - diffs[j - 2])
        best[j] = max(best[j - 1], best[j - 2] + max(0, gain))
    return k * x - best[k]
