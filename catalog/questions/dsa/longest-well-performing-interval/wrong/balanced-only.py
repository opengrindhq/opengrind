def longest_well_performing(hours: list[int]) -> int:
    # Wrong on purpose: only intervals with equal tiring and restful days are counted.
    first = {0: 0}
    best = 0
    score = 0
    for i, h in enumerate(hours, 1):
        score += 1 if h > 8 else -1
        if score in first:
            best = max(best, i - first[score])
        else:
            first[score] = i
    return best
