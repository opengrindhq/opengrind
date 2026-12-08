def max_distinct_colours(colours: list[int], k: int) -> int:
    counts = {}
    best = 0
    for i, colour in enumerate(colours):
        counts[colour] = counts.get(colour, 0) + 1
        if i >= k:
            old = colours[i - k]
            counts[old] -= 1
            if counts[old] == 0:
                del counts[old]
        if i >= k - 1:
            best = max(best, min(k, len(counts) + 1))
    return best
