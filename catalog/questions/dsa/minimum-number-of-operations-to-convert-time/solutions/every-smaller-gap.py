def convert_time(current: str, correct: str) -> int:
    def minutes(clock: str) -> int:
        return int(clock[:2]) * 60 + int(clock[3:])

    gap = minutes(correct) - minutes(current)
    fewest = [0] * (gap + 1)  # fewest[t]: the fewest operations that cover t minutes
    for total in range(1, gap + 1):
        best = fewest[total - 1] + 1  # a step of 1 always fits
        for step in (5, 15, 60):
            if step <= total:
                best = min(best, fewest[total - step] + 1)
        fewest[total] = best
    return fewest[gap]
