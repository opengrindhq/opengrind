def capture_forts(forts: list[int]) -> int:
    # Wrong on purpose: only looks for an empty spot to the right of each of our forts.
    n = len(forts)
    best = 0
    for i in range(n):
        if forts[i] != 1:
            continue
        j = i + 1
        while j < n and forts[j] == 0:
            j += 1
        if j < n and forts[j] == -1:
            best = max(best, j - i - 1)
    return best
