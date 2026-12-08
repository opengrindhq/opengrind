def max_consecutive_ones(s: str, k: int) -> int:
    if '0' not in s:
        return len(s)
    # Zero positions, with sentinels at -1 and len(s) standing in for the ends of the row.
    zeros = [-1] + [i for i, c in enumerate(s) if c == '0'] + [len(s)]
    best = 0
    left = 1
    for right in range(1, len(zeros) - 1):
        while zeros[right] - zeros[left] + 1 > k:
            left += 1
        best = max(best, zeros[right + 1] - zeros[left - 1] - 1)
    return best
