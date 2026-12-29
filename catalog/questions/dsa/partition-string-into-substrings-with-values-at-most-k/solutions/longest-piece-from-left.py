def minimum_partition(s: str, k: int) -> int:
    pieces = 0
    i = 0
    n = len(s)
    while i < n:
        value = 0
        j = i
        # Grow the piece while its value stays at most k. One more digit always makes it bigger.
        while j < n:
            digit = int(s[j])
            longer = value * 10 + digit
            if longer > k:
                break
            value = longer
            j += 1
        if j == i:
            return -1  # this digit alone is above k
        pieces += 1
        i = j
    return pieces
