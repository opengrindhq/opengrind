def min_operations(s1: str, s2: str, x: int) -> int:
    diffs = [i for i in range(len(s1)) if s1[i] != s2[i]]
    k = len(diffs)
    if k % 2:
        return -1
    # saving[j]: the most saved using only the first j differences.
    saving = [0] * (k + 1)
    for j in range(2, k + 1):
        gain = x - (diffs[j - 1] - diffs[j - 2])
        saving[j] = max(saving[j - 1], saving[j - 2] + max(0, gain))
    return (k // 2) * x - saving[k]
