def capture_forts(forts: list[int]) -> int:
    # Wrong on purpose: measures the gap between any two forts, even when both are under our command.
    best = 0
    last = None
    for i, fort in enumerate(forts):
        if fort == 0:
            continue
        if last is not None:
            best = max(best, i - last - 1)
        last = i
    return best
