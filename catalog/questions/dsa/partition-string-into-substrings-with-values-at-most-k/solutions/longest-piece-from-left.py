def minimum_partition(s: str, k: int) -> int:
    pieces = 0
    i = 0
    n = len(s)
    while i < n:
        value = 0
        j = i
        # Grow the piece while its value stays at most k; a piece never shrinks as it grows.
        while j < n and value * 10 + int(s[j]) <= k:
            value = value * 10 + int(s[j])
            j += 1
        if j == i:
            return -1
        pieces += 1
        i = j
    return pieces
