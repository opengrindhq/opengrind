def max_distinct_colours(colours: list[int], k: int) -> int:
    # Wrong on purpose: counts distinct colours per run and never allows the repaint.
    best = 0
    for start in range(len(colours) - k + 1):
        best = max(best, len(set(colours[start:start + k])))
    return best
