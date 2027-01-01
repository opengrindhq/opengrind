def split_painting(segments: list[list[int]]) -> list[list[int]]:
    last_end = max(end for start, end, color in segments)
    painting = []
    before: list[int] = []  # the colors on the spot just to the left
    # Spot x is the stretch from x to x + 1. Ask every segment whether it covers it.
    for x in range(1, last_end):
        mixed = []
        total = 0
        for start, end, color in segments:
            if start <= x < end:
                mixed.append(color)
                total += color
        if mixed and mixed == before:
            painting[-1][1] = x + 1  # the very same colors: the piece grows
        elif mixed:
            painting.append([x, x + 1, total])
        before = mixed
    return painting
