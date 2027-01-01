def min_operations(s1: str, s2: str, x: int) -> int:
    diffs = [i for i in range(len(s1)) if s1[i] != s2[i]]
    k = len(diffs)
    if k % 2:
        return -1
    pairs = k // 2
    bill = pairs * x  # every pair cleared by a flip costing x
    # saving[j]: the most taken off the bill using only the first j differences.
    saving = [0] * (k + 1)
    for j in range(2, k + 1):
        left = diffs[j - 2]
        right = diffs[j - 1]
        gap = right - left
        refund = max(0, x - gap)
        joined = saving[j - 2] + refund
        skipped = saving[j - 1]
        most = max(skipped, joined)
        saving[j] = most
    return bill - saving[k]
