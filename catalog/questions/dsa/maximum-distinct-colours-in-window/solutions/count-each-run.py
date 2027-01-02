def max_distinct_colours(colours: list[int], k: int) -> int:
    best = 0
    for start in range(len(colours) - k + 1):
        seen = set()  # the different colours in this run
        spare = -1  # a ball whose colour the run already has
        for i in range(start, start + k):
            if colours[i] in seen:
                spare = i
            else:
                seen.add(colours[i])
        reach = len(seen)
        if spare >= 0:
            reach += 1  # repaint the spare ball in a new colour
        best = max(best, reach)
    return best
