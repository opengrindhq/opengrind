def closest_target(words: list[str], target: str, start_index: int) -> int:
    # Wrong on purpose: measures the straight gap along the list and never wraps around.
    best = -1
    for i, word in enumerate(words):
        if word == target:
            d = abs(i - start_index)
            if best == -1 or d < best:
                best = d
    return best
