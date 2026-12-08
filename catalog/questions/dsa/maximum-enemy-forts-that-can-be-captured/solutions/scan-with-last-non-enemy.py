def capture_forts(forts: list[int]) -> int:
    best = 0
    last = None
    for i, fort in enumerate(forts):
        if fort == 0:
            continue
        if last is not None and forts[last] != fort:
            best = max(best, i - last - 1)
        last = i
    return best
