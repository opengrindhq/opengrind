def minimum_partition(s: str, k: int) -> int:
    # Wrong on purpose: a piece must be strictly below k, so a piece worth exactly k is refused.
    pieces = 0
    i = 0
    n = len(s)
    while i < n:
        value = 0
        j = i
        while j < n and value * 10 + int(s[j]) < k:
            value = value * 10 + int(s[j])
            j += 1
        if j == i:
            return -1
        pieces += 1
        i = j
    return pieces
