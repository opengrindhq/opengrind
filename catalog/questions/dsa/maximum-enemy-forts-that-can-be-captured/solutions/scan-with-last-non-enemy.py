def capture_forts(forts: list[int]) -> int:
    best = 0
    last = -1
    for i in range(len(forts)):
        if forts[i] == 0:
            continue
        if last >= 0:
            gap = i - last - 1
            captured = 0
            if forts[last] != forts[i]:
                captured = gap
            best = max(best, captured)
        last = i
    return best
