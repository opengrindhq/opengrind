def capture_forts(forts: list[int]) -> int:
    n = len(forts)
    best = 0
    for i in range(n):
        if forts[i] != 1:
            continue
        for step in (-1, 1):
            j = i + step
            while 0 <= j < n and forts[j] == 0:
                j += step
            low = min(i, j)
            high = max(i, j)
            passed = high - low - 1
            captured = 0
            if 0 <= j < n and forts[j] == -1:
                captured = passed
            best = max(best, captured)
    return best
