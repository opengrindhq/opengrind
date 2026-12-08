def max_score(a: list[int], b: list[int]) -> int:
    # Wrong on purpose: each weight takes the best product ahead of the last pick, with no look ahead.
    total = 0
    pos = 0
    for k in range(4):
        last_start = len(b) - (4 - k)
        j = max(range(pos, last_start + 1), key=lambda j: a[k] * b[j])
        total += a[k] * b[j]
        pos = j + 1
    return total
