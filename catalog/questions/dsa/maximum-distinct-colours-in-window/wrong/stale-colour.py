def max_distinct_colours(colours: list[int], k: int) -> int:
    # Wrong on purpose: a colour whose last ball has left the run keeps its entry.
    counts = {}
    best = 0
    for i, colour in enumerate(colours):
        counts[colour] = counts.get(colour, 0) + 1
        if i >= k:
            gone = i - k
            old = colours[gone]
            counts[old] -= 1
        if i >= k - 1:
            distinct = len(counts)
            reach = min(k, distinct + 1)
            best = max(best, reach)
    return best
