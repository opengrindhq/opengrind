def max_distinct_colours(colours: list[int], k: int) -> int:
    counts = {}  # each colour in the run -> how many balls have it
    best = 0
    for i, colour in enumerate(colours):
        counts[colour] = counts.get(colour, 0) + 1
        if i >= k:
            gone = i - k  # the ball that leaves the run
            old = colours[gone]
            counts[old] -= 1
            if counts[old] == 0:
                del counts[old]  # the last ball of this colour left
        if i >= k - 1:
            distinct = len(counts)
            reach = min(k, distinct + 1)
            best = max(best, reach)
    return best
