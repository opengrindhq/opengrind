def closest_target(words: list[str], target: str, start_index: int) -> int:
    n = len(words)
    best = -1
    for i, word in enumerate(words):
        if word == target:
            gap = abs(i - start_index)
            around = n - gap
            d = min(gap, around)
            if best == -1 or d < best:
                best = d
    return best
