def min_operations(s1: str, s2: str, x: int) -> int:
    # Wrong on purpose: pairs the differences in fixed order and never skips one to meet a far partner.
    diffs = [i for i in range(len(s1)) if s1[i] != s2[i]]
    if len(diffs) % 2:
        return -1
    total = 0
    for j in range(0, len(diffs), 2):
        total += min(x, diffs[j + 1] - diffs[j])
    return total
